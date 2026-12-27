# Recover at every stage without loss or repeat

## Overview

The laptop sleeps, restarts and loses power. Each piece of work therefore moves through saved stages, and the
host resumes from the last saved one. Architecture section 10 requires reload, check and continue; section 11
requires that a restart at any stage of an action causes no loss and no duplicate.

**stage** — state saved in a committed transaction before the next effect happens

**outside effect** — change the host cannot take back or look up afterwards, such as a sent email

The test scenarios for every acceptance criterion are in [tests.md](tests.md).

## Description

**The rule.** The host commits the intent, performs the effect, then commits the result. Each effect is one of
three kinds.

| Kind | Examples | On restart |
| --- | --- | --- |
| Local, in the database | save action, advance marker, record approval | Committed or absent; nothing to repair |
| Repeatable by key | `POST /api/jobs` | Send again with the saved key and body, or find the job first |
| Outside | SMTP send, WhatsApp send | Never repeated; mark unclear |

**Start-up sequence** — `RecoveryService` runs before the other hosted services.

1. `ApprovalExpiry` marks overdue requests Expired, before any approval is accepted.
2. Running actions with an `outside_attempts` row and no result become Failed, "outcome unclear".
3. Deliveries in `Sending` become `Unclear`; `Pending` ones are delivered.
4. Engine requests not ended are reconciled: `Saved`, `Sending` and `Unknown` go to the sender; `Accepted`
   ones are read with `GET /api/jobs/{id}` and then followed.
5. Actions in `Proposed` are gated; `Running` actions with no effect yet run their handler.
6. `WakeQueue` reloads `Pending` and `Handling` wake-ups in saved order.
7. Missed timers and research times each raise one wake-up.

If Tutti is unreachable, steps 1 to 3 and 5 to 7 still complete, the UI works, and step 4 retries.

**Recovery at each stage of an action.**

| Crash point | Saved state found | Resumption |
| --- | --- | --- |
| During a thinking step | engine request for `(wake_up, step, attempt)` | The runner waits for that request; no second job |
| Before the step is saved | request ended, no wake step | The saved result is read again; answer, count and Proposed rows commit together |
| After Proposed | `Proposed` | Gate again |
| During the gate decision | `Proposed`, since decision and state commit together | Gate again |
| After Waiting is saved | `Waiting`, approval and notice rows in the same transaction | Notice delivered if `Pending` |
| While the notice is sent | delivery `Sending` | `Unclear`; the request stays visible in the UI |
| After approval | `Running`, approval `Approved` | Handler runs |
| Before a job is sent | engine request `Saved` | Send |
| After the send, before the job ID | `Sending` or `Unknown` | Same key, or search by title, as in [send jobs](../../engine/send-jobs/README.md) |
| After the job ID | `Accepted` | Follow |
| After the result, before Done | request ended, `ResultHandledAt` null | Handle; the flag commits with the state |
| During an outside send | `outside_attempts` open | Failed, unclear |

**Test instrument.** `ICrashPoint.Reach(name)` is called at each boundary in the table. The production
implementation does nothing. The test host throws there and abandons the process, then starts a new one on
the same folder.

## Requirements

| L2 ID | Refines (L1) | Requirement |
|-------|--------------|-------------|
| `L2-061` | `L1-014` | After a restart the host must reload wake-ups, check unfinished jobs and continue. |
| `L2-062` | `L1-014` | A restart at each stage of an action must cause no loss and no duplicate. |

## Diagrams

### System context

After a restart the host asks Tutti what happened to its jobs and tells the owner what stayed unclear.

![System context — Recover at every stage without loss or repeat](diagrams/c4-context.png)

### Containers

The database holds every stage, so no other container keeps state that recovery needs.

![Containers — Recover at every stage without loss or repeat](diagrams/c4-container.png)

### Components

One service orders the steps; each step belongs to the feature that owns the data.

![Components — Recover at every stage without loss or repeat](diagrams/c4-component.png)

### Class structure

The crash point is the only hook that exists for tests.

![Class structure — Recover at every stage without loss or repeat](diagrams/class-structure.png)

### Behaviour — recover after a restart

Expiry and unclear outcomes are settled before anything can send or approve.

![Behaviour — recover after a restart — Recover at every stage without loss or repeat](diagrams/sequence-recover.png)
