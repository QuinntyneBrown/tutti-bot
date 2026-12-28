# 113 Mark and confirm goals made from outside text

**Status:** Completed

**Type:** Slice

**Journey:** Withstand hostile content

**Effort:** 0.5

## Goal

A goal that came from outside text is marked until the owner confirms it.

## Links

- Parent epic [014 — Withstand hostile content](014-withstand-hostile-content.md).
- Depends on [101](101-ask-before-a-bot-changes-a-goal.md), [108](108-make-tainted-outside-actions-ask.md).
- Requirements: [L2](../specs/L2.md) L2-009 AC3, AC6.
- Design: [design: actions/contain-untrusted-content](../detailed-designs/actions/contain-untrusted-content/README.md), [ADR 0023](../adr/0023-choices-the-delivery-plan-makes.md).
- Mocks: [goals/untrusted](../mocks/pages/goals/untrusted.html).

## Files likely to change

- `src/TuttiBot.Host/Features/Goals/GoalEndpoints.cs`
- `src/TuttiBot.Application/Goals/GoalService.cs`
- `src/TuttiBot.Infrastructure/Data/SqliteGoalStore.cs`
- `src/TuttiBot.Application/Think/GoalsSection.cs`
- `src/TuttiBot.Application/Goals/GoalChangeHandler.cs`
- `src/tutti-bot-web/projects/app/src/app/features/goals/goals-page/goals-page.ts`
- `src/tutti-bot-web/projects/app/src/app/features/goals/goals-page/goals-page.html`
- `src/tutti-bot-web/projects/app/src/app/features/goals/goals-page/goals-page.scss`
- `src/tutti-bot-web/projects/app/src/app/features/goals/goals-api.ts`
- `tests/e2e/pages/goals-page.ts`
- `tests/TuttiBot.Host.Tests/GoalConfirmTests.cs` (new)
- `tests/e2e/journeys/goal-confirm.spec.ts` (new)

## Acceptance test to write first

- File: `tests/TuttiBot.Host.Tests/GoalConfirmTests.cs`
- Test: `A_goal_from_outside_text_stays_fenced_until_confirmed`
- Expected failure before the change: no mark is kept.

## Cases

- Page objects: `goals-page.ts`.
- Success: `GoalsPage.confirm()` removes the warning.
- Failure: Only the owner's request confirms; a model answer cannot.
- Recovery: A restart keeps the mark.

## Acceptance criteria

- [x] The test above now passes. It was first seen to fail for want of a confirm route; then because an approved change was not marked. The mark itself existed since 101.
- [x] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [x] L2-009 AC3: Given web, file or third-party text, when it is included, then it is delimited and labelled with its source, and text inside it that imitates the delimiters is escaped.
- [x] L2-009 AC6: Given any included text, message, memory or record carries the untrusted mark, when the step runs, then the wake-up is marked as having held untrusted text.
- [x] The screen matches the named mock states and passes the accessibility check in both themes.
- [x] `npm ci` and `npm test` pass (run where IPv6 is absent, so the two IPv6 cases of `StartFailureTests` could not run).
- [x] The change is UTF-8 text, tests included, with no binary file. It is 25 KiB: it was committed directly, so the 24 KiB limit for patches passed between jobs was not needed.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
