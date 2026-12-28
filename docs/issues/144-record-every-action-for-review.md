# 144 Record every action for review

**Status:** Completed

**Type:** Slice

**Journey:** Review the action log

**Effort:** 1

## Goal

Each end state and rejection is logged with all fields and no route can edit it.

## Links

- Parent epic [031 — Review the action log](031-review-the-action-log.md).
- Depends on [116](116-expire-an-unanswered-request.md).
- Requirements: [L2](../specs/L2.md) L2-040 AC1, AC2, AC4.
- Design: [design: actions/execute-actions](../detailed-designs/actions/execute-actions/README.md), [ADR 0010](../adr/0010-actions-policy-and-approvals.md).
- Mocks: none named; this item adds no new screen state.

## Files likely to change

- `src/TuttiBot.Application/Actions/IActionLog.cs`
- `src/TuttiBot.Infrastructure/Data/SqliteActionLog.cs`
- `src/TuttiBot.Application/Actions/ActionLogEntry.cs` (new)
- `src/TuttiBot.Application/Actions/ActionGate.cs`
- `tests/TuttiBot.Host.Tests/ActionLogTests.cs` (new)

## Acceptance test to write first

- File: `tests/TuttiBot.Host.Tests/ActionLogTests.cs`
- Test: `Each_end_state_is_logged_with_decision_and_channel`
- Expected failure before the change: decision and channel are missing.

## Cases

- Page objects: none; checked at the code or host boundary.
- Success: Done, Failed, Declined, Expired and rejected actions have entries.
- Failure: No UI API route edits or deletes an entry.
- Recovery: A restart writes no duplicate entry.

## Acceptance criteria

- [x] The test above was seen to fail, because no action that ended was logged at all, and now passes.
- [x] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [x] L2-040 AC1: Given an action in any end state, when the log is read, then it shows bot, kind, content, reason, policy result, approval decision and channel, outcome and times.
- [x] L2-040 AC2: Given a rejected action, when it is processed, then it is logged with why.
- [x] L2-040 AC4: Given the UI API, when a client tries to edit or delete a log entry, then there is no route that does so.
- [x] `npm ci` and `npm test` pass (run where IPv6 is absent, so the two IPv6 cases of `StartFailureTests` could not run).
- [x] The change is UTF-8 text, tests included, with no binary file. It is 41 KiB: it was committed directly, so the 24 KiB limit for patches passed between jobs was not needed.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
