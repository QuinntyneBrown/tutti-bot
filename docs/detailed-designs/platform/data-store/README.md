# Keep data, lay out the solution and report health

## Overview

Tutti Bot is one product in six parts: four .NET projects, an Angular UI and a Node sidecar. This feature
covers the ground the other features stand on: the project layout, the single SQLite database with its
migrations, and the health screen and diagnostic logs.

**bot-private row** — row that holds one bot's data and carries that bot's ID

**shared row** — row all bots read, carrying the writer and source instead of an owning bot

**diagnostic log** — rolling structured log of the host's operation, separate from the action log

The test scenarios for every acceptance criterion are in [tests.md](tests.md).

## Description

**Solution layout.** Dependencies point inwards. An architecture test enforces them (`L2-073`).

| Project | Holds | May depend on |
| --- | --- | --- |
| `src/TuttiBot.Domain` | Entities, value objects, state rules | nothing |
| `src/TuttiBot.Application` | Use cases, the section 2 components, interfaces | Domain |
| `src/TuttiBot.Infrastructure` | SQLite, engine client, email, files, embeddings, credential stores, sidecar process | Application, Domain |
| `src/TuttiBot.Host` | Composition, hosted services, API, static UI, commands | all three |
| `src/tutti-bot-web` | Angular workspace: the copied `components` library and the `app` project | the host's API only |
| `src/whatsapp-sidecar` | Node and Baileys message relay | the sidecar protocol only |
| `tests/` | Test projects, the test host, fakes and Playwright journeys | any |

Each C# and TypeScript file declares one type. The host runs no agent CLI; long work is a Tutti job.

**Storage** ([ADR 0018](../../../adr/0018-database-and-data-access.md)).

- `Database` — opens connections with the pragmas of ADR 0018 and offers `InTransaction`.
- `MigrationRunner` — reads `user_version`, refuses a newer schema, copies the database, then applies each
  pending `NNNN_name.sql` in its own transaction. A failure rolls back and stops the start (`L2-074`). After
  all succeed and `integrity_check` passes, it deletes the copy.
- `InstanceLock` — holds `host.lock` in the data folder with no sharing. The host takes it before it opens
  the database.
- Repositories — one class for each store interface. A repository of private data takes a `BotScope`, a type
  that only the host's bot context creates, and adds `bot_id = $bot` to each statement.

The data folder is `%LOCALAPPDATA%\TuttiBot` on Windows and `~/Library/Application Support/TuttiBot` on
macOS. The host sets mode `0700` on macOS and an owner-only access list on Windows.

**Tables.** Migration `0001` creates the schema below. Times are UTC ISO 8601 text. IDs are UUID text.

| Table | Scope | Main columns and constraints |
| --- | --- | --- |
| `bots` | private | `id`, `name` unique ignoring case, `purpose`, `agents_file`, `status`, limit columns |
| `goals`, `goal_notes` | private | `bot_id`, `title`, `description`, `status`, `follow_up_on`, `untrusted` |
| `research_times`, `research_runs` | private | `bot_id`, `local_time`; runs unique on `(bot_id, local_date, local_time)` |
| `watched_folders`, `seen_files`, `check_markers` | private | `bot_id`, path or check name, marker |
| `wake_ups`, `wake_steps` | private | `bot_id`, `state`, `dedupe_key` unique, `step_count`, `tainted` |
| `conversations`, `messages` | private, or shared for a meeting | `bot_id`, `meeting_id`, `sender`, `channel`, `text`, `untrusted`, `too_long`, unique `external_id` and `action_id` |
| `extraction_batches` | private | `bot_id`, message range, `state`, `attempts`, `next_try_at` |
| `research_results` | private | `bot_id`, request, summary, findings with address and time |
| `memories`, `memory_sources`, `suppressed_messages` | private | `bot_id`, `type`, `text`, `vector`, `model`, `owner_corrected`, `untrusted` |
| `actions`, `approvals`, `outside_attempts` | private | `bot_id`, `state`, `policy_result`; actions unique on `(wake_up_id, step, ordinal)` |
| `policy_overrides`, `call_counts` | private | `bot_id`; counts keyed on `(bot_id, local_date)` |
| `watch_items`, `price_readings` | private | `bot_id`, `next_check_at`; readings hold amount, currency, time, source |
| `engine_requests` | private | `bot_id`, `purpose`, `body`, `key`, `state`, `job_id`, `first_sent_at`, `next_try_at`, `last_event_id`, `last_output_at`, `stall_reported_at`, `result`, `handled_at`, `retry_of`, `conversation_id`, `batch_id`, `memory_ids`, `rebuild`; unique `(action_id, attempt)`; unique `(wake_up_id, step, attempt, rebuild)` |
| `reply_timings` | private | `bot_id`, `message_id`, queued, run, host and total milliseconds |
| `contacts`, `entities`, `life_events`, `life_event_contacts`, `follow_up_bots` | shared | `written_by`, `source`, `written_at`, `untrusted` |
| `meetings`, `meeting_participants`, `meeting_parts`, `minutes` | shared | minutes unique on `meeting_id`, `untrusted` |
| `action_log` | kept | insert only; `bot_id`, redactable `content` and `reason` |
| `notices`, `deliveries`, `callback_deliveries` | product | dedupe keys unique |
| `sessions` | product | hashes of session ID and token, `last_used_at` |
| `sent_message_ids` | product | WhatsApp IDs the host sent |
| `settings`, `policy_defaults`, `health_checks` | product | key and value, including the owner number and default bot |

**Health and logs.**

- `HealthService` — keeps the last state and check time of Tutti, each profile, WhatsApp, email, the
  embedding model and each bot's limits in `health_checks`.
- `DiagnosticLogger` — a `Microsoft.Extensions.Logging` provider that writes one JSON object to each line:
  `time`, `level`, `event`, and `botId`, `wakeUpId`, `actionId`, `jobId` where they apply. Log calls pass
  IDs and codes, never message text, memory text or secrets. Files roll daily and are removed after 14 days.
- `GET /api/health` and the Health screen show the states. `action_log` is not a diagnostic log and is never
  rolled.

## Requirements

| L2 ID | Refines (L1) | Requirement |
|-------|--------------|-------------|
| `L2-073` | `L1-018` | The code must be organised as `TuttiBot.Domain`, `TuttiBot.Application`, `TuttiBot.Infrastructure`, `TuttiBot.Host`, `tutti-bot-web`, `whatsapp-sidecar` and `tests`, with one host process running every bot. |
| `L2-074` | `L1-018` | All product data must be in one local database with versioned migrations and vector search. |
| `L2-075` | `L1-018` | The owner must be able to see the health of Tutti, profiles, channels, indexing and limits, and read structured logs. |

## Diagrams

### System context

The owner reads health in Tutti Bot, which depends on Tutti, WhatsApp and a mail server.

![System context — Keep data, lay out the solution and report health](diagrams/c4-context.png)

### Containers

One host process owns the database and the logs; the UI and the sidecar reach data only through it.

![Containers — Keep data, lay out the solution and report health](diagrams/c4-container.png)

### Components

Migration and locking run before any repository is used.

![Components — Keep data, lay out the solution and report health](diagrams/c4-component.png)

### Class structure

Private repositories require a `BotScope`; shared ones do not.

![Class structure — Keep data, lay out the solution and report health](diagrams/class-structure.png)

### Behaviour — open the database at start

The host takes the lock, checks the schema version and migrates before any hosted service starts.

![Behaviour — open the database at start — Keep data, lay out the solution and report health](diagrams/sequence-start.png)

### Behaviour — show health

The screen reads saved states; it starts no check of its own.

![Behaviour — show health — Keep data, lay out the solution and report health](diagrams/sequence-health.png)
