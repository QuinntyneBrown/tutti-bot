# Tutti Bot: architecture

Date: 2026-12-25
Status: Draft for review

This describes how the requirements fit together. The decision records explain why, and show which choices are settled.

## 1. Overview

```mermaid
flowchart LR
    owner([Owner])
    whatsapp([WhatsApp])
    subgraph laptop [Laptop]
        ui[Local web UI]
        host[Tutti Bot host .NET Worker Service]
        db[(Local database and vector search)]
        sidecar[WhatsApp sidecar Node and Baileys]
        engine[Tutti engine]
        clis[Agent CLIs]
    end
    owner --> ui
    owner <--> whatsapp
    ui <--> host
    host <--> db
    host -- jobs --> engine
    engine -- events and callbacks --> host
    engine --> clis
    host <--> sidecar
    sidecar <--> whatsapp
```

| Process | Responsibility | Not its job |
| --- | --- | --- |
| Bot host | Bots, wake-ups, chat, memory, policy, approvals, UI API | Long-running work |
| Tutti engine | Queue, jobs, workflows, retries, agent CLIs, results | Deciding what work matters |
| WhatsApp sidecar | Passing messages to and from WhatsApp | Any decision, including approvals |

## 2. Inside the host

One process runs every bot. ASP.NET Core serves the UI and its API, bound to loopback only. Hosted services do the background work.

| Component | Role |
| --- | --- |
| HeartbeatService | Runs each bot's C# checks on a timer |
| EventWatchers | Turn folder changes, job events and messages into wake-ups |
| WakeQueue | One in-memory channel per bot, backed by a database table |
| BotRunner | Handles one wake-up at a time for each bot |
| ContextBuilder | Assembles the agents file, purpose, goals, memories and current state |
| Thinker | Asks the model for the next step and validates the answer |
| ActionGate | Checks policy, then runs an action or asks for approval |
| EngineClient | Sends jobs to Tutti and follows them |
| MemoryService | Extracts, stores, corrects and recalls memories |
| ChannelRouter | Delivers messages to the UI, WhatsApp or email |

The channel makes wake-ups immediate. The table makes them survive a restart. A wake-up is saved before it enters the channel and marked done after it is handled.

### Suggested solution layout

```text
src/
  TuttiBot.Domain          Bots, goals, memories, actions, approvals
  TuttiBot.Application     Use cases and interfaces
  TuttiBot.Infrastructure  Database, engine client, email, file watching
  TuttiBot.Host            Worker service, API, UI hosting
  tutti-bot-web            Angular UI
  whatsapp-sidecar         Node and Baileys
tests/
```

## 3. The wake cycle

```mermaid
sequenceDiagram
    participant T as Timer or event
    participant C as C#35; checks
    participant B as BotRunner
    participant M as Model
    participant G as ActionGate
    participant E as Tutti engine
    T->>C: Anything changed?
    alt Nothing changed
        C->>C: Stop, with no model call
    else Something changed
        C->>B: Wake-up with the changes
        B->>M: Purpose, goals, memories and changes
        M-->>B: Proposed actions as JSON
        B->>G: Check each action
        alt Runs freely
            G->>E: Create job
        else Needs approval
            G->>G: Save request and notify owner
        end
    end
```

**Checks.** Each check compares the world with a saved marker and returns what changed. Examples are a finished job, a stalled job, a new file, a due follow-up or a watchlist item due for a recheck. A chat message always wakes the bot.

**Research times.** Web news doesn't change anything locally. Each bot therefore has scheduled research times, and reaching one counts as a change. Otherwise a proactive bot with no local events would never look.

**Actions.** The model returns actions in a fixed JSON shape. The host rejects unknown actions and invalid values. The model proposes an action, and C# code decides whether it runs.

**Limits.** Each wake-up has a maximum number of steps, and each bot has a daily call limit.

## 4. Working with the engine

### Creating work

The host signs in to Tutti with a client token created for Tutti Bot. For the MVP it uses only the documented client API:

- `POST /api/jobs` creates each job, with `dependsOn` for order.
- `Idempotency-Key` is derived from the bot's saved action, so a retry can't create a second job.
- `output.schema` asks for JSON, and Tutti checks it.
- `localOnly: true` keeps jobs containing personal information on this laptop.
- `timeLimitSeconds` bounds every job.

`dependsOn` controls order but doesn't pass one job's results to the next. When a job needs earlier results, the host waits for them and includes them in the next prompt.

### Following work

The host listens to job events and also accepts signed callbacks. The saved job ID links each result to its request, chat and bot. After a restart, the host reads the status of every unfinished job. "How's it going?" is answered from this state.

### What needs to change in Tutti

A client token can't create workflows or schedules today. The full product needs a permission the owner can grant to one client, to create workflows and schedules and control the ones it created. Until then the host links jobs and keeps schedules itself. The two choices sit behind `IEngineClient`, so moving to native workflows won't affect the bots. See ADR 0003.

### Thinking

Tutti calls signed-in agent CLIs, not a model API. "The same provider as Tutti" therefore means that a bot's thinking also goes through those CLIs, as a short Tutti job with JSON output. The cost is a delay for queueing and starting the CLI on every chat reply. That delay hasn't been measured, and it is the first thing to test. See ADR 0004.

## 5. Data

| Private to one bot | Shared by all bots |
| --- | --- |
| Agents file, purpose, goals | Contacts |
| Chats and messages | Entities |
| Memories and their vectors | Life events |
| Wake-ups, actions, watchlist | Meetings and their minutes |

```mermaid
flowchart TD
    BOT -- has --> GOAL
    BOT -- has --> CONVERSATION
    BOT -- owns --> MEMORY
    BOT -- proposes --> ACTION
    CONVERSATION -- contains --> MESSAGE
    MEMORY -- comes from --> MESSAGE
    ACTION -- may need --> APPROVAL
    ACTION -- creates --> ENGINE_JOB
    MEETING -- includes --> BOT
    MEETING -- produces --> MEMORY
    CONTACT -- involved in --> LIFE_EVENT
```

Memory queries always filter by bot ID inside MemoryService. A bot can't supply another bot's ID.

The bot reads shared data through defined queries, not SQL written by the model.

## 6. Memory

This is the working design until the research is done.

1. Save every message as it happens.
2. Extract key facts, preferences and decisions once a conversation has been quiet for a while.
3. Compare them with existing memories to add, replace or ignore each one.
4. Store the text, a vector, its type, source and dates.
5. Recall the few most relevant memories before the model is called.

Goals, contacts, prices and job states are ordinary records, not memories. They need exact answers, and similarity search doesn't give those.

Agent CLIs don't produce embeddings, so vectors need a separate model. A local one keeps the text on the laptop and has no charge per call.

After a meeting, each bot stores its own copy of the memories from the whole meeting. The minutes are stored once.

## 7. Actions and approvals

An action has a kind, such as `research.run`, `photos.edit`, `email.send` or `money.spend`. The policy maps each kind to run or ask. A bot can override the defaults. Unknown kinds ask.

```mermaid
stateDiagram-v2
    Proposed --> Running: policy says run
    Proposed --> Waiting: policy says ask
    Waiting --> Running: approved
    Waiting --> Declined: declined
    Waiting --> Expired: too old
    Running --> Done
    Running --> Failed
```

An approval is tied to the exact content shown. If the price, recipient or text changes, the bot asks again. If the outcome of an outside action is unclear, such as a timeout while sending, the host doesn't repeat it automatically.

## 8. Security

Research is the main exposure. Research jobs read untrusted pages. Tutti runs its built-in agent CLIs with unrestricted permissions, so a page that tricks the agent could read files or use signed-in accounts without reaching ActionGate.

The design response:

1. Research runs under a separate agent profile limited to web reading, with no shell and no file access beyond its output. Tutti supports custom profiles whose arguments it leaves unchanged. Whether each CLI can enforce these limits needs testing.
2. Jobs only gather or prepare. Sending, signing up and spending belong to the host, which holds the credentials.
3. Web content is treated as data. It can't approve an action or change a bot's purpose, and it isn't saved as something the owner said.

### Other measures

- The UI and sidecar endpoints listen on loopback only. The UI uses a session and CSRF protection, because other pages in the browser can also call a local address.
- The host authenticates the sidecar with a shared secret.
- Tokens and passwords live in Windows Credential Manager or macOS Keychain.
- WhatsApp approvals must come from the owner's number and match an open request's code.
- Every action is logged with its reason, policy result and outcome.

**What "local" means.** The UI, database and vectors stay on the laptop. Prompts, including recalled memories, still go to the AI provider.

## 9. Installation

Tutti's installers run the engine inside the owner's signed-in session: a scheduled task at sign-in on Windows and a LaunchAgent on macOS. That gives the engine access to the CLIs' sign-ins. Tutti Bot should start the same way. It means the bots start when the owner signs in, not at the lock screen after a reboot. See ADR 0001.

The host starts, watches and restarts the sidecar.

## 10. When things fail

| Failure | Behaviour |
| --- | --- |
| Tutti is stopped | Keep the action, tell the owner, retry with the same key |
| Agent CLI is signed out or at its limit | Show Tutti's reason and pause proactive work |
| Model returns invalid JSON | Retry once, then report the failure |
| Host restarts | Reload wake-ups, check unfinished jobs, continue |
| WhatsApp disconnects | Show it in the UI and use email |
| Embedding model is unavailable | Save messages now and index them later |

## 11. Tests that matter most

- A heartbeat with no changes makes no model call.
- An action set to ask can't reach its handler without a matching approval.
- One bot can't recall another bot's memories.
- A restart at each stage of an action causes no loss and no duplicate.
- A research page containing hostile instructions causes no outside action.
- Deleting a memory removes it from recall.
