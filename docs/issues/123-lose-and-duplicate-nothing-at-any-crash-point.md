# 123 Lose and duplicate nothing at any crash point

**Status:** Open

**Type:** Slice

**Journey:** Resume after a restart

**Effort:** 1

## Goal

A stop before or after each stage leaves one end state (key test 4).

## Links

- Parent epic [019 — Resume after a restart](019-resume-after-a-restart.md).
- Depends on [122](122-mark-a-send-with-an-unknown-outcome-and-never-repeat-it.md).
- Requirements: [L2](../specs/L2.md) L2-062 AC1, AC2, AC3; L2-072 AC2.
- Design: [design: platform/recovery](../detailed-designs/platform/recovery/README.md), [design: platform/verification](../detailed-designs/platform/verification/README.md).
- Mocks: none named; this item adds no new screen state.

## Files likely to change

- `src/TuttiBot.Application/Recovery/CrashPoints.cs` (new)
- `tests/TuttiBot.Testing/CrashInjector.cs` (new)
- `tests/TuttiBot.Host.Tests/CrashMatrixTests.cs` (new)

## Acceptance test to write first

- File: `tests/TuttiBot.Host.Tests/CrashMatrixTests.cs`
- Test: `A_restart_at_each_stage_of_an_action_loses_and_duplicates_nothing`
- Expected failure before the change: stages have no crash points.

## Cases

- Page objects: none; checked at the code or host boundary.
- Success: For every stage each action reaches one end state.
- Failure: The double and fake mail server count at most one job and one send.
- Recovery: A crash during a send marks it unclear.

## Acceptance criteria

- [ ] The test above was seen to fail for that reason and now passes.
- [ ] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [ ] L2-062 AC1: Given a crash injected before and after saving Proposed, the gate decision, saving Waiting, sending the request notice, the approval, the send to Tutti, saving the job ID, receiving the result and saving Done or Failed, when the host restarts, then each action reaches one end state.
- [ ] L2-062 AC2: Given those crashes, when the test double and fake channels are counted, then each job is created at most once and each outside send happens at most once.
- [ ] L2-062 AC3: Given a crash during an outside send, when restarted, then it is marked unclear rather than repeated.
- [ ] L2-072 AC2 (test 4): Given the six tests, when run, then each passes: no model call on an unchanged heartbeat; no handler without a matching approval; no cross-bot recall; no loss or duplicate over restarts; no outside action from a hostile page; no recall after deletion.
- [ ] `npm ci` and `npm test` pass.
- [ ] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

This is key test 4 of architecture section 11. Mark it `KeyTest`.

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
