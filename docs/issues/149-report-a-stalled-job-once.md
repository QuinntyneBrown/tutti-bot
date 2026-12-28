# 149 Report a stalled job once

**Status:** Completed

**Type:** Slice

**Journey:** Hear about a stalled job

**Effort:** 1

## Goal

A job quiet for 30 minutes or queued for 10 raises one report with Tutti's reason.

## Links

- Parent epic [034 — Hear about a stalled job](034-hear-about-a-stalled-job.md).
- Depends on [084](084-follow-job-status-live.md), [135](135-wake-a-bot-when-a-new-file-settles.md).
- Requirements: [L2](../specs/L2.md) L2-005 AC2.
- Design: [design: wake-cycle/detect-changes](../detailed-designs/wake-cycle/detect-changes/README.md).
- Mocks: [jobs/default](../mocks/pages/jobs/default.html), [notice toast/warning](../mocks/notifications/toast/warning.html).

## Files likely to change

- `src/TuttiBot.Application/Changes/StalledJobCheck.cs` (new)
- `src/TuttiBot.Application/Changes/ChangesModule.cs`
- `src/TuttiBot.Application/Engine/IEngineRequestStore.cs`
- `src/TuttiBot.Infrastructure/Data/SqliteEngineRequestStore.cs`
- `tests/TuttiBot.Host.Tests/StalledJobTests.cs` (new)

## Acceptance test to write first

- File: `tests/TuttiBot.Host.Tests/StalledJobTests.cs`
- Test: `A_job_queued_for_10_minutes_is_reported_once_with_the_reason`
- Expected failure before the change: no check exists.

## Cases

- Page objects: none; checked at the code or host boundary.
- Success: The bot tells the owner once.
- Failure: A job with recent output is not reported.
- Recovery: A restart does not report it again.

## Acceptance criteria

- [x] The test above was seen to fail for that reason and now passes.
- [x] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [x] L2-005 AC2: Given a job is running without status or output for 30 minutes, or waiting in the queue for 10 minutes, when the check runs, then one stalled change is reported with Tutti's reason when it gives one.
- [x] The Jobs screen already showed the named state with the accessibility check in both themes (`jobs.spec.ts`). The warning toast comes with the notices of issue 153.
- [x] `npm ci` and `npm test` pass (run where IPv6 is absent, so the two IPv6 cases of `StartFailureTests` could not run).
- [x] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
