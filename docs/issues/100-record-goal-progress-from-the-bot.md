# 100 Record goal progress from the bot

**Status:** Open

**Type:** Slice

**Journey:** Give a bot direction

**Effort:** 0.5

## Goal

A bot adds a progress note to a goal without asking.

## Links

- Parent epic [011 — Give a bot direction](011-give-a-bot-direction.md).
- Depends on [074](074-decide-run-or-ask-by-policy-and-keep-action-states.md), [099](099-edit-order-and-remove-goals.md).
- Requirements: [L2](../specs/L2.md) L2-003 AC4.
- Design: [design: bots/manage-bots](../detailed-designs/bots/manage-bots/README.md).
- Mocks: [goals/progress](../mocks/pages/goals/progress.html).

## Files likely to change

- `src/TuttiBot.Application/Goals/GoalProgressKind.cs` (new)
- `src/TuttiBot.Application/Goals/GoalProgressHandler.cs` (new)
- `src/TuttiBot.Application/Goals/GoalsModule.cs`
- `src/TuttiBot.Infrastructure/Data/SqliteGoalStore.cs`
- `src/tutti-bot-web/projects/app/src/app/features/goals/goals-page/goals-page.ts`
- `src/tutti-bot-web/projects/app/src/app/features/goals/goals-page/goals-page.html`
- `src/tutti-bot-web/projects/app/src/app/features/goals/goals-page/goals-page.scss`
- `src/TuttiBot.Host/Features/Goals/GoalEndpoints.cs`
- `tests/TuttiBot.Host.Tests/GoalProgressTests.cs` (new)
- `tests/e2e/journeys/goal-progress.spec.ts` (new)
- `tests/e2e/pages/goals-page.ts`

## Acceptance test to write first

- File: `tests/TuttiBot.Host.Tests/GoalProgressTests.cs`
- Test: `A_progress_proposal_adds_a_note_without_asking`
- Expected failure before the change: `goal.progress` is not registered.

## Cases

- Page objects: `goals-page.ts`.
- Success: `GoalsPage` shows the note with its time.
- Failure: A note for another bot's goal is rejected and logged.
- Recovery: A repeated wake-up adds the note once.

## Acceptance criteria

- [ ] The test above was seen to fail for that reason and now passes.
- [ ] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [ ] L2-003 AC4: Given a model proposes `goal.progress`, when it runs, then a dated note is added and the goal's title, description and status are unchanged.
- [ ] The screen matches the named mock states and passes the accessibility check in both themes.
- [ ] `npm ci` and `npm test` pass.
- [ ] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
