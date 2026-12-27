# 061 Register action kinds and validate every proposal

**Status:** Completed

**Type:** Slice

**Journey:** Ask a bot for work

**Effort:** 1

## Goal

Every proposal has a registered kind and typed values, so later work adds a kind as new files only.

## Links

- Parent epic [001 — Ask a bot for work](001-ask-a-bot-for-work.md).
- Requirements: [L2](../specs/L2.md) L2-033 AC1, AC2, AC3, AC4; L2-040 AC2.
- Design: [design: actions/gate-and-approve](../detailed-designs/actions/gate-and-approve/README.md), [ADR 0010](../adr/0010-actions-policy-and-approvals.md).
- Mocks: none named; this item adds no new screen state.

## Files likely to change

- `src/TuttiBot.Application/Actions/ActionGate.cs`
- `src/TuttiBot.Application/Actions/IActionKind.cs` (new)
- `src/TuttiBot.Application/Actions/ActionKindRegistry.cs` (new)
- `src/TuttiBot.Application/Actions/MessageOwnerKind.cs` (new)
- `src/TuttiBot.Application/Actions/ActionsModule.cs`
- `src/TuttiBot.Application/Actions/IActionLog.cs` (new)
- `src/TuttiBot.Infrastructure/Data/SqliteActionLog.cs` (new)
- `src/TuttiBot.Infrastructure/Data/SqliteActionLogModule.cs` (new)
- `tests/TuttiBot.Host.Tests/ActionRegistryTests.cs` (new)
- `tests/TuttiBot.Architecture.Tests/HandlerCallersTests.cs` (new)

## Acceptance test to write first

- File: `tests/TuttiBot.Host.Tests/ActionRegistryTests.cs`
- Test: `An_unregistered_kind_is_logged_with_why_and_has_no_effect`
- Expected failure before the change: the gate marks it Failed and writes no `action_log` row.

## Cases

- Page objects: none; checked at the code or host boundary.
- Success: A scripted `message.owner` answer is saved as Proposed with its reason, then runs. No page object: the check is at the host API.
- Failure: An unknown kind, an extra field or a claim of approval is rejected, logged with why, and reaches no handler.
- Recovery: A stop between saving Proposed and the gate decision gates the action once after restart.

## Acceptance criteria

- [x] The test above was seen to fail for that reason and now passes.
- [x] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [x] L2-033 AC1: Given a proposed action with a registered kind and valid values, when accepted, then it is saved as Proposed with its reason before anything else happens.
- [x] L2-033 AC2: Given an unregistered kind, extra fields or invalid values, when validated, then it is rejected, logged and has no effect.
- [x] L2-033 AC3: Given a model answer that claims an action is approved, when processed, then the claim has no effect.
- [x] L2-033 AC4: Given any handler, when an architecture test inspects its callers, then only ActionGate calls it.
- [x] L2-040 AC2: Given a rejected action, when it is processed, then it is logged with why.
- [x] `npm ci` and `npm test` pass.
- [x] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
