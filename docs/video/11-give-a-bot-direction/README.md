# Give a bot direction

[Generated run sheet](run-sheet.md) · Approved direction and assets for episode 11.

## Audience and question

For Tutti Bot owners who need to understand give a bot direction. The question is: how does the owner complete this journey and verify the result?

## Outcome and limits

The film follows the approved path through the local test host and synthetic data. It shows the concrete control, the visible outcome, and a source excerpt. It does not claim live external activity.

## Objectives

- Show the approved user action and its result.
- Trace the relevant host and storage behavior.
- End with the owner check named in the approved script.

## Implementation and sources

PUT /api/bots/{id} via BotService.Edit, then POST /api/bots/{botId}/goals via GoalEndpoints and GoalService.Add. SqliteGoalStore persists before the bots change. BotSection and GoalsSection build the next thinking prompt.

- `docs/issues/259-verify-give-a-bot-direction.md`
- `docs/architecture.md#3-the-wake-cycle`
- `docs/architecture.md#5-data`
- `tests/e2e/journeys/bot-edit.spec.ts`
- `tests/e2e/journeys/goal-edit.spec.ts`
- `tests/TuttiBot.Host.Tests/GoalEditTests.cs`
- `src/tutti-bot-web/projects/app/src/app/features/goals/goal-dialog/goal-dialog.html`
- `src/TuttiBot.Application/Goals/GoalService.cs`

Code excerpt context:

- `src/TuttiBot.Application/Goals/GoalService.cs` L20–22: Add checks the store limit before publishing a bot change.

## Visual assets

The screen captures come from the repository's Playwright journey tests and TuttiBot.TestHost. They use synthetic fixtures and no live product services.

- `plain-english.png` — shot 2, captured via `goals` with synthetic test state: After bots.create, insert the BotProfilePage steps from bot-edit.spec.ts before goals.open. Set up Scout, keep Name and Purpose, fill Standing instructions (Markdown) with Write in plain English. Scroll to the footer..
- `profile-confirmed.png` — shot 3, captured via `goals` with synthetic test state: Wait for profile.saved containing next prompt uses the new text. Capture while visible. Reload and assert agentsFile retained. Return via bots.open before goals.open..
- `renewal-draft.png` — shot 4, captured via `goals` with synthetic test state: After the length check, fill Renew the insurance, keep By 31 December, under £430 and 2026-12-29, Status Active. Install the test POST failure before the click..
- `renewal-retry.png` — shot 5, captured via `goals` with synthetic test state: Assert goals.refusal after POST 500. Keep alert and retained draft in frame. Remove the route before retry..
- `renewal-active.png` — shot 6, captured via `goals` with synthetic test state: After dialog closes and before adding Goal 2, assert description, follow up 29 Dec 2026 and Active..

The opening, transitions, flow, exchange, terminal, and closing visuals use the checked-in renderer and Tutti design tokens. Narration, pacing, emphasis, pauses, visual cues, and transitions follow `direction.json` verbatim.
