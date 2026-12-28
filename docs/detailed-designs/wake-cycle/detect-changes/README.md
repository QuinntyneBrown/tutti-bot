# Detect changes and research times

## Overview

A bot costs a model call only when something changed. C# checks compare the world with a saved marker on a
timer, watchers report events at once, and each scheduled research time counts as a change.

**check** — C# function that compares one source with its saved marker and returns what changed

**marker** — saved position of a check, such as the last job event handled

**research time** — local clock time at which a bot looks for news even though nothing local changed

The test scenarios for every acceptance criterion are in [tests.md](tests.md).

## Description

**Checks.** `ICheck.RunAsync(bot, marker)` returns changes and a new marker.

| Check | Marker | Change reported |
| --- | --- | --- |
| `JobEndedCheck` | `handled_number` of the last ended *action* job (research, photo, general) that was reported | job name and result, once |
| `StalledJobCheck` | per job, `stall_reported_at` | running with no status change and no `last_output_at` for 30 min, or queued and waiting for 10 min, with Tutti's reason |
| `NewFileCheck` | `seen_files` path, size, time | a file whose size and time match across two looks 1 s apart |
| `FollowUpCheck` | `reported_for` date | goal or shared record follow-up due |
| `WatchItemCheck` | `next_check_at` | item due for a recheck |
| `ResearchTimeCheck` | local date and time that ran last | research time reached |

`HeartbeatService` runs a bot's checks every `HeartbeatMinutes` (default 5). `ResearchScheduler` ticks every
15 s so that a research time does not wait for a heartbeat. Each check runs in its own `try`; a failure is
logged and leaves that marker unchanged.

**Model jobs.** Thinking, extraction, comparison and minutes jobs belong to work that is already waiting for
them. Their end raises no wake-up, or a bot would wake itself without limit. A stalled one raises an owner
notice instead of a wake-up. Its notice and `stall_reported_at` are saved in the same transaction as the markers. Queue
time and silence count from `status_at`, when the host learned of the status, and silence never from before the host
started. Nothing is called stalled while Tutti does not answer (proposed by an agent). Each handled end gets the next `handled_number`, and the marker of `JobEndedCheck`
is the last number it reported. `CheckSignals` has the check run as soon as an end was handled; after a stop the
heartbeat finds it.

**Saving.** One transaction inserts the wake-up and advances the markers. The marker therefore moves only when
the wake-up is saved. Runs of a bot's checks never overlap, so no two compare with the same marker. One run
raises one wake-up that lists everything its checks found.

**Watchers.** `FolderWatcher` wraps `FileSystemWatcher`. It waits for the file to settle, resolves links and
the full path, and ignores and logs anything outside the watched folder. A watcher error or restart only
loses speed, since `NewFileCheck` scans the folder. `EngineFollower` and `CallbackEndpoint` both report an
ended job; its end is handled once, so one wake-up is raised.

**Research times.** `ResearchSchedule` computes the due instants in the computer's time zone. A time that a
clock change skips runs at the next minute that exists. A repeated time runs once, because the marker
is the local time that ran last. All times missed while stopped become one wake-up. `ResearchScheduler` runs the
check alone, so its wake-up holds nothing from outside; `ContextBuilder` leaves the rest of that out (as built).

## Requirements

| L2 ID | Refines (L1) | Requirement |
|-------|--------------|-------------|
| `L2-004` | `L1-002` | C# checks must run for each active bot on a timer, compare the world with a saved marker and return only what changed. |
| `L2-005` | `L1-002` | The checks must detect a finished job, a stalled job, a new file, a due follow-up and a watchlist item due for a recheck. |
| `L2-006` | `L1-002` | Folder changes, job events and messages must become wake-ups without waiting for the timer. |
| `L2-008` | `L1-002` | Each bot must have research times set by the owner, and reaching one must count as a change. |

## Diagrams

### System context

Changes come from the clock, from watched folders and from Tutti.

![System context — Detect changes and research times](diagrams/c4-context.png)

### Containers

All detection runs inside the host and stores its markers in the database.

![Containers — Detect changes and research times](diagrams/c4-container.png)

### Components

Timer and watchers both end at the wake queue.

![Components — Detect changes and research times](diagrams/c4-component.png)

### Class structure

Every check has the same shape, so one failing check does not stop the others.

![Class structure — Detect changes and research times](diagrams/class-structure.png)

### Behaviour — heartbeat

With no change, nothing is saved and no job is sent.

![Behaviour — heartbeat — Detect changes and research times](diagrams/sequence-heartbeat.png)

### Behaviour — a file and a research time

A settled file wakes within 2 s, and a research time wakes with no local change.

![Behaviour — a file and a research time — Detect changes and research times](diagrams/sequence-events.png)
