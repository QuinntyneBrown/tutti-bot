# Be remembered by a bot

[Generated run sheet](run-sheet.md) · Approved direction and assets for episode 13.

## Audience and question

For Tutti Bot owners who need to understand be remembered by a bot. The question is: how does the owner complete this journey and verify the result?

## Outcome and limits

The film follows the approved path through the local test host and synthetic data. It shows the concrete control, the visible outcome, and a source excerpt. It does not claim live external activity.

## Objectives

- Show the approved user action and its result.
- Trace the relevant host and storage behavior.
- End with the owner check named in the approved script.

## Implementation and sources

GET /api/bots/{botId}/memories reads the list. PUT /api/bots/{botId}/memories/{memoryId} calls MemoryService.Correct, saves text and available vector and publishes memories. DeferredIndexer handles missing vectors. RecallSection uses RecallService before thinking.

- `docs/issues/242-backend-deferred-memory-indexing.md`
- `docs/architecture.md#6-memory`
- `tests/e2e/journeys/memories.spec.ts`
- `tests/TuttiBot.Host.Tests/ExtractionTests.cs`
- `src/tutti-bot-web/projects/app/src/app/features/memories/memories-page/memories-page.html`
- `src/TuttiBot.Application/Memory/RecallService.cs`

Code excerpt context:

- `src/TuttiBot.Application/Memory/RecallService.cs` L8–8: Recall caps nearest matches within one bot above the similarity floor.

## Visual assets

The screen captures come from the repository's Playwright journey tests and TuttiBot.TestHost. They use synthetic fixtures and no live product services.

- `harbour-memory.png` — shot 3, captured via `fix` with synthetic test state: Seed the exact WRONG and Tea at four. via remember. Open Memories, verify Scout in Bot and frame the harbour row before memories.correct..
- `memory-editor.png` — shot 4, captured via `fix` with synthetic test state: Inside memories.correct after opening the dialog, before clearing, verify Memory contains Ana parks at the harbour..
- `bakery-draft.png` — shot 5, captured via `fix` with synthetic test state: Run the empty validation off camera. After filling RIGHT with the one-shot failure route armed, capture before the first nonempty save..
- `bakery-retry.png` — shot 6, captured via `fix` with synthetic test state: Fail the first nonempty PUT once and assert the unchanged warning, retained bakery text and original row..
- `bakery-saved.png` — shot 7, captured via `fix` with synthetic test state: Wait for hidden dialog, Memory corrected toast, RIGHT with badge and no WRONG. Include the unbadged Tea at four. row..

The opening, transitions, flow, exchange, terminal, and closing visuals use the checked-in renderer and Tutti design tokens. Narration, pacing, emphasis, pauses, visual cues, and transitions follow `direction.json` verbatim.
