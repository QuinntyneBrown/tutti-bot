# 122 Mark a send with an unknown outcome and never repeat it

**Status:** Open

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

- [ ] The test above was seen to fail for that reason and now passes.
- [ ] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [ ] L2-038 AC1: Given a timeout while an email is sent, when the action ends, then it is Failed with "outcome unclear" and no second send occurs.
- [ ] L2-038 AC2: Given a restart while an outside action was in flight, when the host starts, then it is marked the same way and not repeated.
- [ ] `npm ci` and `npm test` pass.
- [ ] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
