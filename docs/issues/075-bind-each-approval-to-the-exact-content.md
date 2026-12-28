# 075 Bind each approval to the exact content

**Status:** Completed

**Type:** Slice

**Journey:** Approve an action

**Effort:** 1

## Goal

An asking action reaches its handler only with an approval that matches the content shown (key test 2).

## Links

- Parent epic [002 — Approve an action](002-approve-an-action.md).
- Depends on [063](063-name-the-key-tests-and-failure-rows-and-keep-doubles-isolated.md), [074](074-decide-run-or-ask-by-policy-and-keep-action-states.md).
- Requirements: [L2](../specs/L2.md) L2-036 AC1, AC2, AC3, AC4, AC5; L2-042 AC2, AC3; L2-072 AC2.
- Design: [design: actions/gate-and-approve](../detailed-designs/actions/gate-and-approve/README.md).
- Mocks: none named; this item adds no new screen state.

## Files likely to change

- `src/TuttiBot.Domain/Actions/ApprovalRequest.cs` (new)
- `src/TuttiBot.Domain/Actions/ContentDigest.cs` (new)
- `src/TuttiBot.Application/Actions/ApprovalService.cs` (new)
- `src/TuttiBot.Application/Actions/IApprovalStore.cs` (new)
- `src/TuttiBot.Infrastructure/Data/SqliteApprovalStore.cs` (new)
- `src/TuttiBot.Infrastructure/Data/Migrations/ (a new migration)`
- `src/TuttiBot.Infrastructure/Data/SqliteApprovalStoreModule.cs` (new)
- `src/TuttiBot.Application/Actions/ActionGate.cs`
- `src/TuttiBot.Application/Actions/ActionsModule.cs`
- `src/TuttiBot.Host/Features/Approvals/ApprovalEndpoints.cs` (new)
- `tests/TuttiBot.Host.Tests/ApprovalGateTests.cs` (new)

## Acceptance test to write first

- File: `tests/TuttiBot.Host.Tests/ApprovalGateTests.cs`
- Test: `An_action_set_to_ask_reaches_no_handler_without_a_matching_approval`
- Expected failure before the change: no approval can be given, and no request is saved for a Waiting action.

## Cases

- Page objects: none; checked at the code or host boundary.
- Success: Approving with the shown digest runs the handler once with the approved content.
- Failure: Changed recipient, price, text, attachment or kind answers 409 with a new request; a used or closed one runs nothing.
- Recovery: Approving twice, also across a restart, runs the action once.

## Acceptance criteria

- [x] The test above was seen to fail for that reason and now passes.
- [x] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [x] L2-036 AC1: Given a Waiting action, when no approval exists, then its handler is never called.
- [x] L2-036 AC2: Given an approval, when the price, recipient, text, attachment or kind differs at execution, then it does not run and a new request is made.
- [x] L2-036 AC3: Given the owner approves, when the handler receives the action, then it receives the approved content.
- [x] L2-036 AC4: Given an approval used once or already declined or expired, when used again, then nothing runs.
- [x] L2-036 AC5: Given a model proposes its own approval or supplies a code, when processed, then nothing is approved.
- [x] L2-042 AC2 (content changed): Given the content changed since it was shown, when the owner selects Approve, then nothing runs and the new request is shown.
- [x] L2-042 AC3: Given Approve selected twice, when processed, then the action runs once.
- [x] L2-072 AC2 (test 2): Given the six tests, when run, then each passes: no model call on an unchanged heartbeat; no handler without a matching approval; no cross-bot recall; no loss or duplicate over restarts; no outside action from a hostile page; no recall after deletion.
- [x] `npm ci` and `npm test` pass (run where IPv6 is absent, so the two IPv6 cases of `StartFailureTests` could not run).
- [x] The change is UTF-8 text, tests included, with no binary file. It is 47 KiB: it was committed directly, so the 24 KiB limit for patches passed between jobs was not needed.

## Notes

This is key test 2 of architecture section 11. Mark it `KeyTest`.

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
