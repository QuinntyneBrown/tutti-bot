# 099 Edit, order and remove goals

**Status:** Completed

**Type:** Slice

**Journey:** Give a bot direction

**Effort:** 1

## Goal

The owner edits, pauses, reorders and deletes goals.

## Links

- Parent epic [011 — Give a bot direction](011-give-a-bot-direction.md).
- Depends on [098](098-add-goals-to-a-bot.md).
- Requirements: [L2](../specs/L2.md) L2-003 AC1, AC2.
- Design: [design: bots/manage-bots](../detailed-designs/bots/manage-bots/README.md), [design system: dialog](../design-system/components/dialog.html).
- Mocks: [goals/offline](../mocks/pages/goals/offline.html), [goals/focus](../mocks/pages/goals/focus.html), [dialog goal-editor/edit](../mocks/dialogs/goal-editor/edit.html), [dialog delete-record/default](../mocks/dialogs/delete-record/default.html), [notice goals-toast/success](../mocks/notifications/goals-toast/success.html).

## Files likely to change

- `src/TuttiBot.Host/Features/Goals/GoalEndpoints.cs`
- `src/TuttiBot.Application/Goals/GoalService.cs`
- `src/TuttiBot.Infrastructure/Data/SqliteGoalStore.cs`
- `src/tutti-bot-web/projects/app/src/app/features/goals/goals-page/goals-page.ts`
- `src/tutti-bot-web/projects/app/src/app/features/goals/goals-page/goals-page.html`
- `src/tutti-bot-web/projects/app/src/app/features/goals/goals-page/goals-page.scss`
- `src/tutti-bot-web/projects/app/src/app/features/goals/goal-dialog/goal-dialog.ts`
- `src/tutti-bot-web/projects/app/src/app/features/goals/goal-dialog/goal-dialog.html`
- `src/tutti-bot-web/projects/app/src/app/features/goals/goal-dialog/goal-dialog.scss`
- `src/tutti-bot-web/projects/app/src/app/features/goals/delete-goal-dialog/delete-goal-dialog.ts` (new)
- `src/tutti-bot-web/projects/app/src/app/features/goals/delete-goal-dialog/delete-goal-dialog.html` (new)
- `src/tutti-bot-web/projects/app/src/app/features/goals/delete-goal-dialog/delete-goal-dialog.scss` (new)
- `src/tutti-bot-web/projects/app/src/app/features/goals/goals-api.ts`
- `tests/e2e/pages/goals-page.ts`
- `tests/TuttiBot.Host.Tests/GoalEditTests.cs` (new)
- `tests/e2e/journeys/goal-edit.spec.ts` (new)

## Acceptance test to write first

- File: `tests/TuttiBot.Host.Tests/GoalEditTests.cs`
- Test: `A_done_goal_leaves_the_prompt_and_a_moved_goal_keeps_its_place`
- Expected failure before the change: goals cannot be changed.

## Cases

- Page objects: `goals-page.ts`.
- Success: `GoalsPage.edit()`, `move()` and `remove()` persist.
- Failure: An edit beyond the limits is refused with the limit.
- Recovery: A failed delete keeps the goal and can be tried again.

## Acceptance criteria

- [x] The test above was seen to fail for that reason and now passes.
- [x] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [x] L2-003 AC1: Given a bot, when the owner adds or edits a goal, then it is stored exactly and no vector search is used to read it.
- [x] L2-003 AC2: Given active, paused and done goals, when a prompt is built, then it holds every active goal and no paused or done goal.
- [x] The screen matches the named mock states and passes the accessibility check in both themes.
- [x] `npm ci` and `npm test` pass (run where IPv6 is absent, so the two IPv6 cases of `StartFailureTests` could not run).
- [x] The change is UTF-8 text, tests included, with no binary file. It is 33 KiB: it was committed directly, so the 24 KiB limit for patches passed between jobs was not needed.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
