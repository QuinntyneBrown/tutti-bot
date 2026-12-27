# Manage bots, their instructions and goals

## Overview

One host process runs every bot. A bot is the unit of privacy and of work: it has its own name, purpose,
standing instructions, goals, chats, memories, actions and watchlist.

**purpose** — owner's statement of what a bot is for, at most 2,000 characters

**agents file** — Markdown file of standing instructions for one bot, at most 8,000 characters, edited only by
the owner

**goal** — exact record of something a bot works toward, with a title, description, status and optional
follow-up date

The test scenarios for every acceptance criterion are in [tests.md](tests.md).

## Description

**Domain.** `Bot` holds `Name` (1 to 60 characters, unique ignoring case), `Purpose`, `AgentsFile`, `Status`
(`Active`, `Paused`, `Deleting`) and `BotLimits`. `Goal` holds `Title` (at most 100), `Description` (at most
500), `GoalStatus` (`Active`, `Paused`, `Done`), `FollowUpOn` and dated `GoalNote`s. A bot has at most 10
active goals. A goal or note written from a tainted wake-up carries `untrusted` until the owner confirms it,
and a research-time prompt leaves it out. `POST /api/bots/{id}/goals/{goalId}/confirm` clears the mark of the
goal and its notes. The control is the [unconfirmed goal mock](../../../mocks/pages/goals/untrusted.html)
([ADR 0023](../../../adr/0023-choices-the-delivery-plan-makes.md)).

**Application.** `CreateBot`, `UpdateBot`, `PauseBot`, `ResumeBot`, `DeleteBot`, `SaveGoal`. Purpose and the
agents file change only through `UpdateBot`, which only an owner API request can call: no action kind writes
them, and an architecture test checks it.

**Pause and resume.** For a paused bot no check runs, no marker moves, and watchers, schedulers and the job
follower raise no wake-up, although job states are still saved. Only messages save wake-ups, which are `Held`.
`ResumeBot` merges those into one and then runs each check once, which finds the new files, ended jobs and due
times, so each kind of missed change is handled at most once.

**Delete.** `DeleteBot` sets `Deleting`, after which `BotRunner`, the checks and `EngineSender` start nothing
new for the bot. It declines open approvals and settles each `Sending` or `Unknown` request (by search, or by
the same key inside the key period) to learn its job ID. It then cancels every unfinished job, and waits while
Tutti is unreachable. Last, one transaction deletes every bot-private row, redacts `content` and `reason` in
the bot's `action_log` rows and gives any follow-up left without a bot to the default bot. Shared records stay.
The default bot can be deleted only after another is chosen, or when it is the only bot. A restart finds
`Deleting` and continues.

**API.** `GET|POST /api/bots`, `GET|PUT|DELETE /api/bots/{id}`, `POST /api/bots/{id}/pause|resume`,
`GET|POST /api/bots/{id}/goals`, `PUT /api/bots/{id}/goals/{goalId}`, `GET|PUT /api/bots/{id}/limits`,
`GET|PUT /api/bots/{id}/research-times`, `GET|POST|DELETE /api/bots/{id}/folders`. A refused field answers `400` problem
details with `errors` for each field.

**UI.** `BotsPage`, `BotProfilePage` and `GoalsPage`, each a component folder, with `bot-create-dialog`,
`bot-delete-dialog` and `goal-dialog`. They use `Panel`, `TextField`, `Textarea`, `Dialog`, `Toast` and
`EmptyState` from `@tutti/components`.

## Requirements

| L2 ID | Refines (L1) | Requirement |
|-------|--------------|-------------|
| `L2-001` | `L1-001` | The owner must be able to create, rename, pause, resume and delete bots, each with a name and a purpose. |
| `L2-002` | `L1-001` | Each bot must have an agents file of standing instructions and a purpose, which only the owner can change. |
| `L2-003` | `L1-001` | Each bot must have goals that are ordinary records with a title, description, status (active, paused or done) and optional follow-up date. |

## Diagrams

### System context

The owner alone defines bots; the model reads what the owner wrote and cannot change it.

![System context — Manage bots, their instructions and goals](diagrams/c4-context.png)

### Containers

The UI edits bots through the host API, and only the host writes the database.

![Containers — Manage bots, their instructions and goals](diagrams/c4-container.png)

### Components

Deletion reaches into approvals and the engine before it erases rows.

![Components — Manage bots, their instructions and goals](diagrams/c4-component.png)

### Class structure

A goal belongs to one bot, and its notes are appended only.

![Class structure — Manage bots, their instructions and goals](diagrams/class-structure.png)

### Behaviour — save a bot

The host validates every field again and names the fix for a refused one.

![Behaviour — save a bot — Manage bots, their instructions and goals](diagrams/sequence-save.png)

### Behaviour — delete a bot

Outstanding work ends first, then private data is erased and the log is redacted.

![Behaviour — delete a bot — Manage bots, their instructions and goals](diagrams/sequence-delete.png)
