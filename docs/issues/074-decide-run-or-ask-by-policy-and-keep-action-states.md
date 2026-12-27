# 074 Decide run or ask by policy and keep action states

**Status:** Completed

**Type:** Slice

**Journey:** Approve an action

**Effort:** 1

## Goal

C# decides from the default policy and a bot override, and an action moves only along its state diagram.

## Links

- Parent epic [002 — Approve an action](002-approve-an-action.md).
- Depends on [061](061-register-action-kinds-and-validate-every-proposal.md).
- Requirements: [L2](../specs/L2.md) L2-034 AC1, AC2, AC3, AC4; L2-035 AC1, AC2, AC3, AC4.
- Design: [design: actions/gate-and-approve](../detailed-designs/actions/gate-and-approve/README.md), [ADR 0010](../adr/0010-actions-policy-and-approvals.md).
- Mocks: none named; this item adds no new screen state.

## Files likely to change

- `src/TuttiBot.Domain/Actions/BotAction.cs`
- `src/TuttiBot.Domain/Actions/ActionState.cs`
- `src/TuttiBot.Domain/Actions/PolicyDecision.cs` (new)
- `src/TuttiBot.Domain/Actions/DefaultPolicy.cs` (new)
- `src/TuttiBot.Application/Actions/ActionGate.cs`
- `src/TuttiBot.Application/Actions/IPolicyStore.cs` (new)
- `src/TuttiBot.Infrastructure/Data/SqlitePolicyStore.cs` (new)
- `src/TuttiBot.Infrastructure/Data/SqliteActionStore.cs`
- `src/TuttiBot.Application/Actions/IActionStore.cs`
- `src/TuttiBot.Infrastructure/Data/SqlitePolicyStoreModule.cs` (new)
- `src/TuttiBot.Infrastructure/Data/SqliteActionStoreModule.cs` (new)
- `tests/TuttiBot.Domain.Tests/ActionStateTests.cs` (new)
- `tests/TuttiBot.Application.Tests/PolicyTests.cs` (new)

## Acceptance test to write first

- File: `tests/TuttiBot.Application.Tests/PolicyTests.cs`
- Test: `A_kind_without_a_policy_entry_asks`
- Expected failure before the change: every kind but `message.owner` is failed, not set to Waiting.

## Cases

- Page objects: none; checked at the code or host boundary.
- Success: A run kind goes Proposed to Running to Done; an ask kind goes to Waiting; a bot override applies to that bot only.
- Failure: Any other transition is refused and the state is unchanged.
- Recovery: A restart finds Waiting actions still Waiting and calls no handler.

## Acceptance criteria

- [x] The test above was seen to fail for that reason and now passes.
- [x] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [x] L2-034 AC1: Given the default policy of ADR 0010, when a bot proposes `email.send`, `money.spend` or `account.signup`, then it asks.
- [x] L2-034 AC2: Given a registered kind with no policy entry, when proposed, then it asks.
- [x] L2-034 AC3: Given a bot override, when that bot proposes the kind, then the override applies to that bot only.
- [x] L2-034 AC4: Given a model answer or web content, when it tries to change the policy, then nothing changes.
- [x] L2-035 AC1: Given policy run, when gated, then Proposed becomes Running; given ask, then Waiting.
- [x] L2-035 AC2: Given a Waiting action, when approved, declined or expired, then it becomes Running, Declined or Expired.
- [x] L2-035 AC3: Given a Running action, when it ends, then it becomes Done or Failed.
- [x] L2-035 AC4: Given any other transition, when attempted, then it is refused and the state is unchanged.
- [x] `npm ci` and `npm test` pass.
- [x] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
