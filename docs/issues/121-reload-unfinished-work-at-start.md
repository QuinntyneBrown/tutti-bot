# 121 Reload unfinished work at start

**Status:** Open

**Type:** Slice

**Journey:** Resume after a restart

**Effort:** 1

## Goal

At start every wake-up and job is reloaded, the UI works with Tutti down, and missed times run once.

## Links

- Parent epic [019 — Resume after a restart](019-resume-after-a-restart.md).
- Depends on [084](084-follow-job-status-live.md), [102](102-research-at-set-times.md), [116](116-expire-an-unanswered-request.md), [120](120-keep-wake-ups-durable-and-ordered.md).
- Requirements: [L2](../specs/L2.md) L2-061 AC1, AC2, AC3; L2-072 AC3.
- Design: [design: platform/recovery](../detailed-designs/platform/recovery/README.md).
- Mocks: [chat/default](../mocks/pages/chat/default.html).

## Files likely to change

- `src/TuttiBot.Application/Recovery/RecoveryService.cs` (new)
- `src/TuttiBot.Application/Recovery/IRecoveryStep.cs` (new)
- `src/TuttiBot.Application/Recovery/RecoveryModule.cs` (new)
- `src/TuttiBot.Host/Background/RecoveryHostedService.cs` (new)
- `src/TuttiBot.Host/Background/RecoveryHostedServiceModule.cs` (new)
- `tests/TuttiBot.Host.Tests/RestartTests.cs` (new)

## Acceptance test to write first

- File: `tests/TuttiBot.Host.Tests/RestartTests.cs`
- Test: `With_Tutti_down_at_start_the_UI_answers_and_checks_are_retried`
- Expected failure before the change: there is no recovery service.

## Cases

- Page objects: none; checked at the code or host boundary.
- Success: Jobs' statuses are read from Tutti and due timers run once.
- Failure: An unreadable row is logged and the rest load.
- Recovery: A second restart changes nothing.

## Acceptance criteria

- [ ] The test above was seen to fail for that reason and now passes.
- [ ] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [ ] L2-061 AC1: Given unhandled wake-ups and unfinished jobs, when the host restarts, then all are reloaded and each job's status is read from Tutti.
- [ ] L2-061 AC2: Given Tutti is unreachable at start, when the host starts, then the UI still works and the checks are retried.
- [ ] L2-061 AC3: Given a timer or research time passed while stopped, when started, then it runs once.
- [ ] L2-072 AC3 (host restarts): Given each of the six rows of the failure table, when its test runs, then the stated behaviour is observed.
- [ ] The screen matches the named mock states and passes the accessibility check in both themes.
- [ ] `npm ci` and `npm test` pass.
- [ ] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

This is the "host restarts" failure row. Mark it `FailureRow`.

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
