# Follow jobs, accept callbacks and report engine failures

## Overview

After a job exists, the host follows it to its end. It reads the job event stream, accepts Tutti's signed
callbacks and, after a restart, reads each unfinished job. It also handles two failures of the thinking path:
an agent CLI that is signed out or at its limit, and a model answer that is not valid.

**callback** — signed `POST` that Tutti sends to the host when a job ends

**proactive work** — work that no owner message asked for: timer, event and research wake-ups

The test scenarios for every acceptance criterion are in [tests.md](tests.md).

## Description

**Following.** `EngineFollower` keeps at most 20 event streams, the client API's limit, giving them to running
jobs first, then by priority and age. When more jobs are unfinished, one `ListActiveAsync` call every 2 s reads
the status of all the others; one that has left the list is read with `GetJobAsync`. Output lines are not
stored; the follower saves only `last_output_at`, to the minute. Each stream saves `last_event_id`
with the state it applied. One that drops, or is silent for 60 s, is opened again within 2 s with
`Last-Event-ID`. The list has no waiting reasons, so each job without a stream is also read every 20 s.

**Applying a status.** `JobStateMachine.Apply` accepts a status only if `(attempt, rank)` is not lower than
the saved one, where rank orders Blocked and Queued, then Running, then the ended states. An ended state
never changes. A `reset` replay therefore moves nothing backwards. When a job ends, the result is saved, the
handler of its purpose runs, then `handled_at` is saved. A think, extraction, comparison or minutes job resumes the
work that waits for it. An action job sets the action's state and raises one wake-up under the dedupe key
`job:<id>:ended`, and posts in the chat that raised it. Each happens once, whichever of stream, poll or
callback arrives first. Results of `job.run` and `photos.edit` jobs are always marked untrusted, since their
agent is unrestricted and may read anything.

**Handling by purpose** (proposed by an agent). Each round, ended requests with no `handled_at` go to their
purpose's `IJobResultHandler`, which must be safe to repeat. Output that fails its schema is saved as Failed
with no result. A handler that throws is retried next round and holds back no other request.

**Cancel.** `POST /api/work/{id}/cancel` calls `CancelJobAsync`. The row keeps its status until Tutti reports
`Cancelled`. `409` means the job has ended, and the next read shows how. A request that was never sent ends as Cancelled here
(proposed by an agent), and one whose send ended unclearly can be cancelled once Tutti answers. A cancelled thinking
job is not asked again: the bot says that it stopped.

**Callbacks.** `POST /callbacks/tutti/{requestId}`, outside the UI session, on the same loopback listener.

1. Read at most 320 KiB of raw bytes.
2. Derive the secret from the request ID. Compare `Tutti-Signature` in constant time over `t.body`. Refuse a
   `t` more than 300 s away. Either failure answers `401`.
3. An unknown request ID, or a `jobId` that is not the request's, answers `200` and changes nothing. A request
   with no job ID yet adopts the one the signed body names.
4. Read the job for its times and output; if Tutti does not answer in 3 s, use the signed body. Apply the result,
   then save `Tutti-Delivery` and answer `200`. After a stop between the two, Tutti repeats the callback, which
   changes nothing, because an ended state never changes. Deliveries are kept for 7 days.

`JobUpdates` makes every change to a sent request, on the row as it is saved at that moment, so the sender, the
follower and a callback cannot undo each other. Only a job with `localOnly` gets a `callback`, because the address
is on this computer's loopback. The address goes into the saved draft just before the first send and stays the same
for each retry; a callback to an old port is lost, and the follower finds the end.

**Native workflows and schedules** (`L2-032`, Full release). `IWorkScheduler` has `LinkingWorkScheduler`, the
MVP implementation that orders jobs with `dependsOn` and keeps schedules in the host. A
`NativeWorkScheduler` replaces it when `IEngineClient.Capabilities` reports the permission. It records the ID
of each workflow and schedule it creates and controls no other. The routes of the permission do not exist in
Tutti; their shape is `<TO SUPPLY>`, so the double defines a provisional one for the behaviour test only.

**Agent signed out or at its limit.** `AgentStateMonitor` reads `waiting.reason`. `agent-signed-out` and
`agent-limit` set a pause with Tutti's `message`, unchanged, and `until` if given. While paused,
the checks of timers, events and research times wait with their markers, and a wake-up saved before is `Held`. A chat message is saved and its reply
line shows the message. The pause ends at `until`, when a queued job starts running, or when a model job sent for an owner message
succeeds. Tutti may not
recognise these states under a custom profile ([ADR 0017](../../../adr/0017-research-limits.md)), so 3 failed
model jobs in a row also pause, with the last job's summary. Such a pause has no queued job to watch, so it also
ends after 60 minutes; one more failure pauses again.

**Invalid answer.** Tutti fails a job with "The output does not match the schema"; the host's own validation
can also reject a succeeded answer. `AnswerRetryPolicy` creates one new request with a new key and records
`retry_of`. A second failure ends the step, tells the owner and leaves the input unprocessed. The count lives
in the request rows, so a restart does not add a third. Messages that could not be read or compared are tried again
later (`L2-016`), again with one retry each time, and the owner is told only the first time (proposed by an agent).
A retry takes one of the day's calls; without one left, the first answer counts as the failure. What came of a
research job, retry included, is reported by the wake-up that its end raises.

## Requirements

| L2 ID | Refines (L1) | Requirement |
|-------|--------------|-------------|
| `L2-030` | `L1-008` | The host must follow job events, save each job ID with its request, chat and bot, and record results. |
| `L2-031` | `L1-008` | The host must accept Tutti's signed callbacks on a loopback address and verify them before use. |
| `L2-032` | `L1-008` | When Tutti lets the owner grant one client the permission, the host must be able to create workflows and schedules and control the ones it created, behind `IEngineClient`. |
| `L2-059` | `L1-014` | The host must show Tutti's reason and pause proactive work. |
| `L2-060` | `L1-014` | The host must retry once, then report the failure. |

## Diagrams

### System context

Tutti reports by stream and callback; the owner sees states and reasons.

![System context — Follow jobs, accept callbacks and report engine failures](diagrams/c4-context.png)

### Containers

Callbacks arrive on the host loopback listener, and the UI hears changes from the host.

![Containers — Follow jobs, accept callbacks and report engine failures](diagrams/c4-container.png)

### Components

Three sources feed one state machine.

![Components — Follow jobs, accept callbacks and report engine failures](diagrams/c4-component.png)

### Class structure

The state machine owns the order of statuses.

![Class structure — Follow jobs, accept callbacks and report engine failures](diagrams/class-structure.png)

### Behaviour — follow a job to its end

A dropped stream resumes by event ID, and the end is handled once.

![Behaviour — follow a job to its end — Follow jobs, accept callbacks and report engine failures](diagrams/sequence-follow.png)

### Behaviour — signed out, at limit and invalid answer

Tutti's own message pauses proactive work, and a bad answer is retried once.

![Behaviour — signed out, at limit and invalid answer — Follow jobs, accept callbacks and report engine failures](diagrams/sequence-failures.png)
