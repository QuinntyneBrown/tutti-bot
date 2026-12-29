# Get research at set times

[Generated run sheet](run-sheet.md) · Approved direction and assets for episode 12.

## Audience and question

For Tutti Bot owners who need to understand get research at set times. The question is: how does the owner complete this journey and verify the result?

## Outcome and limits

The film follows the approved path through the local test host and synthetic data. It shows the concrete control, the visible outcome, and a source excerpt. It does not claim live external activity.

## Objectives

- Show the approved user action and its result.
- Trace the relevant host and storage behavior.
- End with the owner check named in the approved script.

## Implementation and sources

PUT /api/bots/{botId}/research-times replaces local times. ResearchTimeCheck consults ResearchSchedule.Due and records a marker with the change. A thinking job can propose research.run. The daily fixture scripts message.owner directly. See ResearchTimesTests for blocked research.

- `docs/issues/193-platform-fixtures.md`
- `docs/architecture.md#3-the-wake-cycle`
- `tests/e2e/journeys/research-times.spec.ts`
- `tests/TuttiBot.Host.Tests/ResearchTimesTests.cs`
- `src/tutti-bot-web/projects/app/src/app/features/limits/research-times/research-times.html`
- `src/TuttiBot.Application/Research/ResearchTimeCheck.cs`

Code excerpt context:

- `src/TuttiBot.Application/Research/ResearchSchedule.cs` L18–19: Due selects the newest eligible local time after the last marker.

## Visual assets

The screen captures come from the repository's Playwright journey tests and TuttiBot.TestHost. They use synthetic fixtures and no live product services.

- `local-time.png` — shot 2, captured via `daily` with synthetic test state: Open Scout via limits.open and wait for noTimes. Inside addResearchTime after newTime.fill(at), use the fixture time one hour ahead on its UTC clock. Keep this exact value through reload..
- `every-day.png` — shot 3, captured via `daily` with synthetic test state: Immediately after addResearchTime, assert the new row contains at and Every day, before saving..
- `schedule-save.png` — shot 4, captured via `daily` with synthetic test state: Same unsaved list, scroll to enabled Save before limits.save.click..
- `time-retained.png` — shot 5, captured via `daily` with synthetic test state: Wait for Limits saved, reload and scroll to the single matching limits.times row before scripting the report..
- `price-report.png` — shot 9, captured via `daily` with synthetic test state: Use the scripted message.owner output, advance 3700 seconds, open Scout via bots.chatLink and wait for chat.messages with The price fell to £398.00. No web lookup is scripted..

The opening, transitions, flow, exchange, terminal, and closing visuals use the checked-in renderer and Tutti design tokens. Narration, pacing, emphasis, pauses, visual cues, and transitions follow `direction.json` verbatim.
