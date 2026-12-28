# 124 Ride out a Tutti outage

**Status:** Completed

**Type:** Slice

**Journey:** Ride out a Tutti outage

**Effort:** 1

## Goal

While Tutti is down work is kept, retried with the same key, and the owner is told once.

## Links

- Parent epic [020 — Ride out a Tutti outage](020-ride-out-a-tutti-outage.md).
- Depends on [093](093-state-what-leaves-the-computer-before-the-first-job.md), [094](094-keep-jobs-waiting-for-a-missing-profile-and-say-how-to-add-it.md).
- Requirements: [L2](../specs/L2.md) L2-058 AC1, AC2, AC3, AC4; L2-072 AC3.
- Design: [design: engine/send-jobs](../detailed-designs/engine/send-jobs/README.md), [design: platform/recovery](../detailed-designs/platform/recovery/README.md).
- Mocks: [chat/tutti-stopped](../mocks/pages/chat/tutti-stopped.html), [bots/tutti-stopped](../mocks/pages/bots/tutti-stopped.html), [approvals/tutti-stopped](../mocks/pages/approvals/tutti-stopped.html), [jobs/tutti-stopped](../mocks/pages/jobs/tutti-stopped.html), [meetings/tutti-stopped](../mocks/pages/meetings/tutti-stopped.html).

## Files likely to change

- `src/TuttiBot.Application/Engine/EngineSender.cs`
- `src/TuttiBot.Application/Status/EngineStatusSource.cs` (new)
- `src/TuttiBot.Application/Engine/EngineModule.cs`
- `tests/TuttiBot.Host.Tests/OutageTests.cs` (new)
- `tests/e2e/journeys/outage.spec.ts` (new)
- `tests/e2e/pages/shell-page.ts`

## Acceptance test to write first

- File: `tests/TuttiBot.Host.Tests/OutageTests.cs`
- Test: `An_outage_is_reported_once_and_the_job_is_created_once_after_it`
- Expected failure before the change: no notice is raised.

## Cases

- Page objects: `shell-page.ts`.
- Success: `ShellPage.banner('tutti')` appears at every width and clears.
- Failure: Delays double from 5 s to 5 min.
- Recovery: On return the job is created once.

## Acceptance criteria

- [x] The test above was seen to fail for that reason and now passes.
- [x] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [x] L2-058 AC1: Given Tutti is unreachable or answers 502 or 503, when a job is sent, then the action is kept as unsent and the owner is told once for the outage.
- [x] L2-058 AC2: Given retries, when they run, then the delay doubles from 5 s to at most 5 minutes and each uses the same key and body.
- [x] L2-058 AC3: Given Tutti returns, when the next retry runs, then the job is created once.
- [x] L2-058 AC4: The screens this item changes are usable at 360, 576, 768, 992 and 1200 px, with no sideways scroll or clipped control.
- [x] L2-072 AC3 (Tutti is stopped): Given each of the six rows of the failure table, when its test runs, then the stated behaviour is observed.
- [x] The screen matches the named mock states and passes the accessibility check in both themes.
- [x] `npm ci` and `npm test` pass (run where IPv6 is absent, so the two IPv6 cases of `StartFailureTests` could not run).
- [x] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

This is the "Tutti is stopped" failure row. Mark it `FailureRow`.

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
