# 101 Ask before a bot changes a goal

**Status:** Open

**Type:** Slice

**Journey:** Give a bot direction

**Effort:** 1

## Goal

A bot's change to a goal or purpose waits for approval.

## Links

- Parent epic [011 — Give a bot direction](011-give-a-bot-direction.md).
- Depends on [077](077-approve-a-request-on-screen.md), [100](100-record-goal-progress-from-the-bot.md).
- Requirements: [L2](../specs/L2.md) L2-003 AC3.
- Design: [design: bots/manage-bots](../detailed-designs/bots/manage-bots/README.md), [design: actions/gate-and-approve](../detailed-designs/actions/gate-and-approve/README.md).
- Mocks: [goals/change-waiting](../mocks/pages/goals/change-waiting.html), [approvals/default](../mocks/pages/approvals/default.html).

## Files likely to change

- `src/TuttiBot.Application/Goals/GoalChangeKind.cs` (new)
- `src/TuttiBot.Application/Goals/GoalChangeHandler.cs` (new)
- `src/TuttiBot.Application/Goals/GoalsModule.cs`
- `src/tutti-bot-web/projects/app/src/app/features/goals/goals-page/goals-page.ts`
- `src/tutti-bot-web/projects/app/src/app/features/goals/goals-page/goals-page.html`
- `src/tutti-bot-web/projects/app/src/app/features/goals/goals-page/goals-page.scss`
- `src/TuttiBot.Host/Features/Goals/GoalEndpoints.cs`
- `src/tutti-bot-web/projects/app/src/app/features/approvals/approval-detail/approval-detail.ts`
- `src/tutti-bot-web/projects/app/src/app/features/approvals/approval-detail/approval-detail.html`
- `src/tutti-bot-web/projects/app/src/app/features/approvals/approval-detail/approval-detail.scss`
- `tests/TuttiBot.Host.Tests/GoalChangeTests.cs` (new)
- `tests/e2e/journeys/goal-change.spec.ts` (new)
- `tests/e2e/pages/goals-page.ts`

## Acceptance test to write first

- File: `tests/TuttiBot.Host.Tests/GoalChangeTests.cs`
- Test: `A_goal_change_waits_until_approved`
- Expected failure before the change: the kind is not registered.

## Cases

- Page objects: `goals-page.ts`.
- Success: `GoalsPage` shows the change waiting; approving applies it.
- Failure: Declining leaves the goal unchanged.
- Recovery: A goal edited meanwhile makes the request stale and nothing is overwritten.

## Acceptance criteria

- [ ] The test above was seen to fail for that reason and now passes.
- [ ] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [ ] L2-003 AC3: Given a model proposes `goal.change` and the policy is ask, when the wake-up ends, then the goal is unchanged until the owner approves.
- [ ] The screen matches the named mock states and passes the accessibility check in both themes.
- [ ] `npm ci` and `npm test` pass.
- [ ] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
