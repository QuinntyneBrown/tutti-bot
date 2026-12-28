# 098 Add goals to a bot

**Status:** Completed

**Type:** Slice

**Journey:** Give a bot direction

**Effort:** 1

## Goal

The owner adds goals on the Goals screen and active ones appear in the bot's prompt.

## Links

- Parent epic [011 — Give a bot direction](011-give-a-bot-direction.md).
- Depends on [062](062-build-the-prompt-from-separate-sections-with-a-budget.md).
- Requirements: [L2](../specs/L2.md) L2-003 AC1, AC2, AC5, AC6.
- Design: [design: bots/manage-bots](../detailed-designs/bots/manage-bots/README.md), [design system: dialog](../design-system/components/dialog.html), [design system: list](../design-system/components/list.html).
- Mocks: [goals/default](../mocks/pages/goals/default.html), [goals/loading](../mocks/pages/goals/loading.html), [goals/empty](../mocks/pages/goals/empty.html), [goals/error](../mocks/pages/goals/error.html), [dialog goal-editor/default](../mocks/dialogs/goal-editor/default.html), [dialog goal-editor/invalid](../mocks/dialogs/goal-editor/invalid.html), [dialog goal-editor/too-many](../mocks/dialogs/goal-editor/too-many.html), [dialog goal-editor/busy](../mocks/dialogs/goal-editor/busy.html), [dialog goal-editor/failed](../mocks/dialogs/goal-editor/failed.html).

## Files likely to change

- `src/TuttiBot.Host/Features/Goals/GoalEndpoints.cs` (new)
- `src/TuttiBot.Application/Goals/GoalService.cs` (new)
- `src/TuttiBot.Application/Goals/IGoalStore.cs` (new)
- `src/TuttiBot.Application/Goals/GoalsModule.cs` (new)
- `src/TuttiBot.Infrastructure/Data/SqliteGoalStore.cs` (new)
- `src/TuttiBot.Infrastructure/Data/SqliteGoalStoreModule.cs` (new)
- `src/TuttiBot.Application/Think/GoalsSection.cs` (new)
- `src/tutti-bot-web/projects/app/src/app/features/goals/goals-page/goals-page.ts`
- `src/tutti-bot-web/projects/app/src/app/features/goals/goals-page/goals-page.html`
- `src/tutti-bot-web/projects/app/src/app/features/goals/goals-page/goals-page.scss`
- `src/tutti-bot-web/projects/app/src/app/features/goals/goal-dialog/goal-dialog.ts` (new)
- `src/tutti-bot-web/projects/app/src/app/features/goals/goal-dialog/goal-dialog.html` (new)
- `src/tutti-bot-web/projects/app/src/app/features/goals/goal-dialog/goal-dialog.scss` (new)
- `src/tutti-bot-web/projects/app/src/app/features/goals/goals-api.ts` (new)
- `tests/e2e/pages/goals-page.ts` (new)
- `tests/TuttiBot.Host.Tests/GoalTests.cs` (new)
- `tests/e2e/journeys/goals.spec.ts` (new)

## Acceptance test to write first

- File: `tests/TuttiBot.Host.Tests/GoalTests.cs`
- Test: `A_saved_goal_appears_in_the_next_prompt_and_a_paused_one_does_not`
- Expected failure before the change: there are no goal routes.

## Cases

- Page objects: `goals-page.ts`.
- Success: `GoalsPage.add()` lists the goal and it survives a restart.
- Failure: A title over 100 characters, a description over 500 or an eleventh active goal is refused with the limit.
- Recovery: A failed save keeps the dialog and its text.

## Acceptance criteria

- [x] The test above was seen to fail for that reason and now passes.
- [x] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [x] L2-003 AC1: Given a bot, when the owner adds or edits a goal, then it is stored exactly and no vector search is used to read it.
- [x] L2-003 AC2: Given active, paused and done goals, when a prompt is built, then it holds every active goal and no paused or done goal.
- [x] L2-003 AC5: Given a title over 100 characters, a description over 500 or an eleventh active goal, when saved, then it is refused with the limit stated.
- [x] L2-003 AC6: The screens this item changes are usable at 360, 576, 768, 992 and 1200 px, with no sideways scroll or clipped control.
- [x] The screen matches the named mock states and passes the accessibility check in both themes.
- [x] `npm ci` and `npm test` pass (run where IPv6 is absent, so the two IPv6 cases of `StartFailureTests` could not run).
- [x] The change is UTF-8 text, tests included, with no binary file. It is 39 KiB: it was committed directly, so the 24 KiB limit for patches passed between jobs was not needed.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
