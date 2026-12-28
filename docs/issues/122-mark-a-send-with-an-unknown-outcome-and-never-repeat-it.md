# 122 Mark a send with an unknown outcome and never repeat it

**Status:** Completed

**Type:** Slice

**Journey:** Resume after a restart

**Effort:** 1

## Goal

A timeout or restart during a send ends as Failed with an unclear outcome.

## Links

- Parent epic [019 — Resume after a restart](019-resume-after-a-restart.md).
- Depends on [119](119-send-an-approved-email.md), [121](121-reload-unfinished-work-at-start.md).
- Requirements: [L2](../specs/L2.md) L2-038 AC1, AC2.
- Design: [design: actions/execute-actions](../detailed-designs/actions/execute-actions/README.md), [design: platform/recovery](../detailed-designs/platform/recovery/README.md).
- Mocks: none named; this item adds no new screen state.

## Files likely to change

- `src/TuttiBot.Application/Actions/OutsideAttempts.cs` (new)
- `src/TuttiBot.Infrastructure/Data/SqliteOutsideAttemptStore.cs` (new)
- `src/TuttiBot.Infrastructure/Data/SqliteOutsideAttemptStoreModule.cs` (new)
- `src/TuttiBot.Application/Email/EmailSendHandler.cs`
- `src/TuttiBot.Application/Actions/UnclearRecoveryStep.cs` (new)
- `tests/TuttiBot.Host.Tests/UnclearOutcomeTests.cs` (new)

## Acceptance test to write first

- File: `tests/TuttiBot.Host.Tests/UnclearOutcomeTests.cs`
- Test: `A_restart_during_a_send_marks_it_unclear_and_sends_nothing`
- Expected failure before the change: it is sent again.

## Cases

- Page objects: none; checked at the code or host boundary.
- Success: A normal send records one attempt and ends Done.
- Failure: A timeout ends as Failed "outcome unclear".
- Recovery: A restart keeps the mark and sends nothing.

## Acceptance criteria

- [x] The test above was seen to fail without the recovery step and now passes; not because it was sent again, which 119 ruled out, but because it stayed Running for good.
- [x] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [x] L2-038 AC1: Given a timeout while an email is sent, when the action ends, then it is Failed with "outcome unclear" and no second send occurs.
- [x] L2-038 AC2: Given a restart while an outside action was in flight, when the host starts, then it is marked the same way and not repeated.
- [x] `npm ci` and `npm test` pass (run where IPv6 is absent, so the two IPv6 cases of `StartFailureTests` could not run).
- [x] The change is UTF-8 text, tests included, with no binary file. It is 37 KiB: it was committed directly, so the 24 KiB limit for patches passed between jobs was not needed.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
