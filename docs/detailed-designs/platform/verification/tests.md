# Test scenarios: Test doubles, key tests and host performance

Design: [README.md](README.md). Levels and shared fixtures are in [testing.md](../../testing.md).

## L2-068: Host performance

| Scenario | AC | Level | Arrange and act | Expected |
| --- | --- | --- | --- | --- |
| TS-068-1 | 1 | I | Performance project: 20 seeded bots, no change; time one heartbeat of all | At most 500 ms and no job sent |
| TS-068-2 | 2 | I | Time 1,000 recalls with and without query embedding, with the real model | 95th percentile at most 200 ms without and 500 ms with |
| TS-068-3 | 3 | I | Time 1,000 UI API reads across bots, chat, work and memories | 95th percentile at most 300 ms |
| TS-068-4 | 4 | I | Seed 10,000 pending wake-ups and start the host | The API answers within 10 s |
| TS-068-5 | 5 | I | Idle 10 minutes with 20 bots; sample CPU and memory, model unloaded | Mean CPU below 1% and memory below 500 MB |

## L2-071: Test doubles

| Scenario | AC | Level | Arrange and act | Expected |
| --- | --- | --- | --- | --- |
| TS-071-1 | 1 | I | Contract tests call every documented route of the Tutti double | Routes, statuses, waiting reasons, key period, streams, callbacks and limits match the client API |
| TS-071-2 | 2 | I | Run the suite twice at once on one computer | Both pass; all folders are temporary and all ports are free loopback ports |
| TS-071-3 | 3 | I | Run the suite with outside network blocked for the test processes | It passes and no connection leaves loopback |
| TS-071-4 | 4 | A | Scan tests for service registration calls, real credential store types and non-loopback addresses | None is found |

## L2-072: The tests that matter most

| Scenario | AC | Level | Arrange and act | Expected |
| --- | --- | --- | --- | --- |
| TS-072-1 | 1 | I | On a clean clone run `npm ci` and `npm test`; then add a failing test to each of the .NET, UI and sidecar suites in turn | All suites run; each added failure fails the command |
| TS-072-2 | 2 | I | Run `dotnet test --filter Category=KeyTest`: unchanged heartbeat, ask without approval, cross-bot recall, restarts, hostile page, deletion | Six tests pass |
| TS-072-3 | 3 | I | Run `Category=FailureRow`: Tutti stopped, agent signed out, invalid JSON, host restart, WhatsApp down, model unavailable | Each shows the behaviour of section 10 |
| TS-072-4 | 4 | A | Read the first comment of every acceptance test | Each names at least one existing L2 ID |
