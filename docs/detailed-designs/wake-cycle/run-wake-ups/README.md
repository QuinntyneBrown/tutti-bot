# Run wake-ups one at a time, within limits

## Overview

A wake-up is the request to let one bot look at what changed. The architecture keeps one in-memory channel for
each bot, backed by a database table, so that a wake-up is immediate and also survives a restart.

**wake-up** — saved record of the changes a bot shall consider, handled once

**step** — one thinking call together with the actions it proposes

**call** — any job that calls a model, retries included

The test scenarios for every acceptance criterion are in [tests.md](tests.md).

## Description

**States.** A wake-up is `Pending`, `Handling`, `Held` or `Done`. `Held` records why: `Paused`, `DailyLimit` with
its local date, or `AgentPaused`. `HeldReleaser` re-evaluates every held row at start and each minute, so a
midnight that passes while the laptop is off still releases it. A job that waits for a missing profile is not
held: it waits in Tutti, and its wake-up stays `Handling`.

**WakeQueue.** `Raise` inserts the row, commits, then writes the ID to the bot's `Channel<Guid>`. At start it
reads `Pending` and `Handling` rows ordered by creation and enqueues them.

**BotRunner.** One task for each bot reads its channel, so one wake-up of a bot is handled at a time while
bots run independently. For each step it:

1. looks for the step's engine request, unique on `(wake_up_id, step, attempt)`; if one exists it waits for
   that one, and reserves and sends nothing;
2. otherwise reserves a call, or holds the wake-up;
3. builds the prompt and asks `Thinker` (see [think](../think/README.md));
4. in one transaction, saves the answer in `wake_steps`, the step count and one `Proposed` action for each
   valid proposal, keyed by wake-up, step and position, and logs the rejected ones;
5. asks `ActionGate` to decide each `Proposed` action of the step, including any left by a crash;
6. continues only if the answer sets `more` and the step count is below the limit.

The wake-up is marked `Done` after its last step. Jobs that actions create are not awaited: their end raises a
new wake-up. A wake-up resumed after a crash starts at the saved step count and replays no saved action. One whose
handling fails keeps its stage, is queued again after a minute up to three times and else waits for the next start,
while later ones go on (proposed by an agent).

A thinking job can wait in Tutti's queue for long. The bot's later wake-ups wait with it, which keeps one at a
time. A `Held` wake-up leaves the channel, so it blocks nothing.

**Limits.** `StepLimit` (default 8, 1 to 20) stops the ninth step and writes "step limit reached" to the
action log and the chat. `CallBudget.TryReserve(bot, today)` is one statement,
`UPDATE call_counts SET used = used + 1 WHERE … AND used < limit`, so two requests cannot share the last call.
Every model job reserves before it is saved: thinking, extraction, comparison, minutes, research, photo,
general and each retry. At the limit the owner is told once that day. At local midnight a new count row
exists and held wake-ups are enqueued.

## Requirements

| L2 ID | Refines (L1) | Requirement |
|-------|--------------|-------------|
| `L2-007` | `L1-002` | Each bot must have an in-memory channel backed by a database table, and one wake-up of a bot must be handled at a time. |
| `L2-011` | `L1-003` | Each wake-up must have a maximum number of steps. |
| `L2-012` | `L1-003` | Each bot must have a daily limit on jobs that call a model, counting every job that calls a model (thinking, memory, minutes, research, photo and general jobs) and their retries. |

## Diagrams

### System context

The owner sets the limits; a held wake-up costs nothing.

![System context — Run wake-ups one at a time, within limits](diagrams/c4-context.png)

### Containers

The queue lives in host memory and its truth lives in the database.

![Containers — Run wake-ups one at a time, within limits](diagrams/c4-container.png)

### Components

The runner takes a budget before every call.

![Components — Run wake-ups one at a time, within limits](diagrams/c4-component.png)

### Class structure

The wake-up keeps its step count and whether it held untrusted text.

![Class structure — Run wake-ups one at a time, within limits](diagrams/class-structure.png)

### Behaviour — handle a wake-up

The row is saved before the channel and marked done after the last step.

![Behaviour — handle a wake-up — Run wake-ups one at a time, within limits](diagrams/sequence-handle.png)
