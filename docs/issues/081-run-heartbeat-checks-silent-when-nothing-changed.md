# 081 Run heartbeat checks, silent when nothing changed

**Status:** Completed

**Type:** Slice

**Journey:** Get a job's result

**Effort:** 1

## Goal

A timer runs each active bot's checks and makes no model call when nothing changed (key test 1).

## Links

- Parent epic [004 — Get a job's result](004-get-a-jobs-result.md).
- Depends on [063](063-name-the-key-tests-and-failure-rows-and-keep-doubles-isolated.md), [065](065-hand-each-ended-job-to-a-handler-for-its-purpose.md).
- Requirements: [L2](../specs/L2.md) L2-004 AC1, AC2, AC3, AC4; L2-072 AC2.
- Design: [design: wake-cycle/detect-changes](../detailed-designs/wake-cycle/detect-changes/README.md), [ADR 0011](../adr/0011-schedules-limits-and-performance.md).
- Mocks: none named; this item adds no new screen state.

## Files likely to change

- `src/TuttiBot.Application/Changes/ICheck.cs` (new)
- `src/TuttiBot.Application/Changes/CheckResult.cs` (new)
- `src/TuttiBot.Application/Changes/CheckRunner.cs` (new)
- `src/TuttiBot.Application/Changes/ICheckMarkerStore.cs` (new)
- `src/TuttiBot.Infrastructure/Data/SqliteCheckMarkerStore.cs` (new)
- `src/TuttiBot.Infrastructure/Data/SqliteCheckMarkerStoreModule.cs` (new)
- `src/TuttiBot.Host/Background/HeartbeatService.cs` (new)
- `src/TuttiBot.Host/Background/HeartbeatServiceModule.cs` (new)
- `tests/TuttiBot.Host.Tests/HeartbeatTests.cs` (new)

## Acceptance test to write first

- File: `tests/TuttiBot.Host.Tests/HeartbeatTests.cs`
- Test: `A_heartbeat_with_no_changes_makes_no_model_call`
- Expected failure before the change: no heartbeat exists, so a seeded change raises no wake-up after 5 minutes.

## Cases

- Page objects: none; checked at the code or host boundary.
- Success: With a fake check reporting a change, one wake-up lists it after 5 minutes and the marker advances with it.
- Failure: With no change nothing is sent; a throwing check keeps its marker, is logged and does not stop the others.
- Recovery: A stop between the wake-up and the marker repeats neither: they commit together.

## Acceptance criteria

- [x] The test above was seen to fail for that reason and now passes.
- [x] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [x] L2-004 AC1: Given the default settings, when 5 minutes pass, then each active bot's checks run once.
- [x] L2-004 AC2: Given no change since the saved marker, when the checks run, then no wake-up is created and no job that calls a model is sent.
- [x] L2-004 AC3: Given a change, when the checks run, then one wake-up lists it and the marker advances only after the wake-up is saved.
- [x] L2-004 AC4: Given one check throws, when the checks run, then the others still run, its marker is unchanged and the failure is logged.
- [x] L2-072 AC2 (test 1): Given the six tests, when run, then each passes: no model call on an unchanged heartbeat; no handler without a matching approval; no cross-bot recall; no loss or duplicate over restarts; no outside action from a hostile page; no recall after deletion.
- [x] `npm ci` and `npm test` pass (run where IPv6 is absent, so the two IPv6 cases of `StartFailureTests` could not run).
- [x] The change is UTF-8 text, tests included, with no binary file. It is 24 KiB: it was committed directly, so the 24 KiB limit for patches passed between jobs was not needed.

## Notes

This is key test 1 of architecture section 11. Mark it `KeyTest`.

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
