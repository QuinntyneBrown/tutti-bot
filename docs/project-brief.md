# Tutti Bot: project brief

| Item | Value |
| --- | --- |
| Display name | Tutti Bot |
| Repository | <https://github.com/QuinntyneBrown/tutti-bot> |
| Source | [architecture.md](architecture.md), dated 2026-12-25, draft for review |

This brief summarises the owner's architecture. [architecture.md](architecture.md) takes precedence where the two differ.

Tutti Bot is a set of personal bots that run on the owner's laptop. Each bot has a purpose, goals and its own memory. A bot wakes when something changes, proposes actions, and runs them or asks the owner first.

## Owner decisions

- Tutti Bot runs its long work through Tutti.
- The Tutti Bot UI has the same design system as Tutti.
- The MVP uses only Tutti's documented client API.

## Users

The user is the owner: the person whose laptop runs Tutti Bot and Tutti. The owner talks to the bots in a local web UI, through WhatsApp and by email, and decides on approval requests.

The architecture describes no other users. Contacts are records that the bots share, not people who use the product.

## Goals

The architecture states no goals as a list. These are derived from it by an agent and are proposed.

1. A bot keeps working toward its goals without being prompted, including research at scheduled times.
2. No action that the policy sets to ask runs without the owner's approval.
3. A bot remembers what matters from its conversations, and one bot cannot read another bot's memories.
4. A restart or an outage loses no work and repeats no work.
5. The UI, database and vectors stay on the laptop.

## Scope

### In scope

- One host process that runs each bot, with a UI and UI API bound to loopback.
- Jobs sent to the Tutti engine, including the jobs that do a bot's thinking.
- A local database with vector search.
- Chat in the UI, and delivery through WhatsApp and email.
- A WhatsApp sidecar that passes messages and makes no decision.
- Installation that starts Tutti Bot when the owner signs in, on Windows and macOS.

### Out of scope

- A second job engine. The queue, retries, agent CLIs and results belong to Tutti.
- Direct calls to a model API for thinking. Thinking goes through Tutti's agent CLIs.
- Access to the UI from another device. The UI listens on loopback only.

### In scope for the full product, not for the MVP

- Workflows and schedules created in Tutti. They need a permission that Tutti does not give a client token today. Until then the host links jobs and keeps schedules itself.

The architecture does not say which of the features below the MVP includes: `<TO SUPPLY>`.

## Features

| Feature | What it does |
| --- | --- |
| Bots | Each bot has an agents file, a purpose, goals, chats, memories, actions and a watchlist of its own. |
| Heartbeat and events | C# checks run on a timer, and folder changes, job events and messages wake a bot. A check that finds no change makes no model call. |
| Scheduled research | Reaching a research time counts as a change. |
| Chat | A message always wakes the bot. The bot answers "How's it going?" from the saved job state. |
| Memory | The bot saves messages, extracts facts, preferences and decisions, and recalls the relevant ones. Memories can be corrected and deleted. |
| Actions and approvals | A policy maps each action kind to run or ask. A bot can override the defaults. Unknown kinds ask. |
| Limits | Each wake-up has a maximum number of steps, and each bot has a daily call limit. |
| Shared records | All bots share contacts, entities, life events, and meetings with their minutes. |
| Channels | Messages reach the owner in the UI, on WhatsApp or by email. Email covers a WhatsApp disconnection. |
| Action log | Every action is logged with its reason, policy result and outcome. |

## Journeys

The journeys are derived from the architecture by an agent and are proposed.

| Journey | Steps |
| --- | --- |
| Give a bot direction | The owner sets a bot's purpose and goals. Later wake-ups use them. |
| Ask for work | The owner sends a message. The bot proposes actions, and the host creates the jobs. |
| Check progress | The owner asks "How's it going?". The bot answers from the saved job state. |
| Decide on a request | The bot shows the exact content of an action. The owner approves or declines it, in the UI or on WhatsApp with the request's code. A changed price, recipient or text brings a new request. An old request expires. |
| Hear about a change | A check finds a finished job, a stalled job, a new file, a due follow-up or a watchlist item due for a recheck. The bot acts on it. |
| Receive research | A research time arrives. The bot sends a research job that only reads and gathers. |
| Manage memory | The owner corrects or deletes a memory. A deleted memory is no longer recalled. |
| Follow a meeting | The minutes are stored once, and each bot keeps its own memories of the meeting. |
| Recover from a failure | The owner sees why work is waiting, such as a stopped Tutti, a signed-out CLI or a disconnected WhatsApp. |

## Constraints

### Technical

- The host is a .NET Worker Service with ASP.NET Core. The web UI is Angular. The WhatsApp sidecar uses Node and Baileys.
- The host signs in to Tutti with a client token created for Tutti Bot, and uses the documented client API.
- The host sends an `Idempotency-Key` derived from the saved action, bounds each job with `timeLimitSeconds`, and sets `localOnly: true` on jobs that contain personal information.
- Tokens and passwords live in Windows Credential Manager or macOS Keychain.
- The host authenticates the sidecar with a shared secret. The UI uses a session and CSRF protection.
- Prompts, including recalled memories, go to the AI provider.

### Design

- Tutti Bot uses Tutti's existing design system. It adds no second brand, palette, type scale or component style.

### Delivery

- [AGENTS.md](../AGENTS.md) holds the project rules, including the limits on tests: no live Tutti, no real messages or email, no spending and no installed service on the development computer.

## Accessibility

The architecture sets no accessibility requirement. Tutti's design system, which Tutti Bot shares, commits to WCAG 2.2 AA. The Tutti Bot UI shall meet that level, including:

- operation of every control by keyboard, with a visible focus indicator;
- text contrast of at least 4.5:1, and 3:1 for large text, in the dark and light themes;
- status shown by more than colour;
- reflow at a width of 320 CSS pixels;
- targets of at least 24 by 24 CSS pixels;
- respect for the reduced-motion setting.

## Success criteria

The architecture names these as the tests that matter most. Each shall pass against test doubles.

1. A heartbeat with no changes makes no model call.
2. An action set to ask cannot reach its handler without a matching approval.
3. One bot cannot recall another bot's memories.
4. A restart at each stage of an action causes no loss and no duplicate.
5. A research page containing hostile instructions causes no outside action.
6. Deleting a memory removes it from recall.

These further criteria are proposed by an agent.

- Each failure in section 10 of the architecture produces the stated behaviour.
- The UI passes the accessibility commitments above.
- The delay of a chat reply through a Tutti job is measured. The acceptable delay is `<TO SUPPLY>`.

## Open questions

An agent found these while comparing the architecture with Tutti's client API reference (`docs/client-api/` in the [Tutti repository](https://github.com/QuinntyneBrown/tutti), commit `c85fea3`). None is settled here. Each needs a decision record in `docs/adr/` or a change by the owner.

Since then, an agent has proposed records for these in [adr](adr/README.md). Item 1 is partly answered: the job draft's `requiredCapabilities` field can select an agent profile ([ADR 0015](adr/0015-untrusted-content-and-restricted-profiles.md)). [ADR 0017](adr/0017-research-limits.md) tests what each CLI enforces, and [ADR 0004](adr/0004-thinking-through-tutti-jobs.md) times the CLIs' share of item 3.

1. **Research profile.** Section 8 runs research under a separate agent profile. The client API's job draft has no field that selects an agent or a profile, and Tutti refuses unknown fields. The MVP therefore has no documented way to meet that measure from Tutti Bot. This matters because a hostile page could read files or use signed-in accounts.
2. **Idempotency period.** Tutti keeps a job's `Idempotency-Key` for 24 hours. A retry after that period can create a second job if the first answer was lost.
3. **Thinking delay.** The delay of a chat reply through a queued job is not measured. The architecture names it as the first thing to test.
4. **Decision records.** The architecture refers to ADR 0001, 0003 and 0004. The repository does not contain them yet.
5. **Embedding model.** Vectors need a model apart from the agent CLIs. The model is not chosen.
6. **Memory design.** The memory design is a working design until the research is done.
