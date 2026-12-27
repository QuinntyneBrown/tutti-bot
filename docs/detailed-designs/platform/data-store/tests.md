# Test scenarios: Keep data, lay out the solution and report health

Design: [README.md](README.md). Levels and shared fixtures are in [testing.md](../../testing.md).

## L2-073: Solution layout and processes

| Scenario | AC | Level | Arrange and act | Expected |
| --- | --- | --- | --- | --- |
| TS-073-1 | 1 | A | Load the four assemblies and inspect their references | Domain references no product assembly; Application references neither Infrastructure nor Host |
| TS-073-2 | 2 | I | Publish the host into a temporary folder; inspect its service registrations and serve the built UI | It runs as a Worker Service with `BackgroundService` workers; Kestrel serves the Angular files and `/api` |
| TS-073-3 | 3 | I | Start the test host with 5 synthetic bots and a fake sidecar; list child processes | One host process and one sidecar process; no further process per bot |
| TS-073-4 | 4 | A | Scan every `.cs` and `.ts` file under `src/` and `tests/` for top-level type declarations | No file declares more than one type |
| TS-073-5 | 5 | I | Run a wake-up whose action needs long work, with process starts recorded | A job reaches the Tutti double; the host starts no agent CLI |

## L2-074: Local data store

| Scenario | AC | Level | Arrange and act | Expected |
| --- | --- | --- | --- | --- |
| TS-074-1 | 1 | I | Start the host on an empty temporary folder | The schema exists and `user_version` equals the latest migration |
| TS-074-2 | 2 | I | Seed a version 1 database with synthetic rows; add a test migration that fails halfway; start | The start fails with the reason; version and rows are unchanged |
| TS-074-3 | 3 | I | Set `user_version` to latest plus 1 and start | The host refuses to open it and writes nothing |
| TS-074-4 | 4 | A | Read `PRAGMA table_info` for every table and compare with the scope list above | Each private table has `bot_id`; each shared table has `written_by` |

## L2-075: Health and diagnostic logs

| Scenario | AC | Level | Arrange and act | Expected |
| --- | --- | --- | --- | --- |
| TS-075-1 | 1 | E | Open Health with the Tutti double up, then stopped, then with a profile missing, WhatsApp down and the model absent | Each dependency shows its state and a last check time that advances |
| TS-075-2 | 2 | I | Run a chat turn with marker strings in the message, memory and secrets; read every log line | Each entry has time and level and the IDs that apply; no marker string appears |
| TS-075-3 | 3 | I | Set the fake clock forward 15 days and roll the logs | Diagnostic files older than 14 days are gone; `action_log` rows remain |
| TS-075-4 | 4 | E | Run the shared viewport check of [testing.md](../../testing.md#viewport-check) on Health | No sideways scroll at 360, 576, 768, 992 and 1200 px; every dependency row and its check time are visible, unclipped and operable |
