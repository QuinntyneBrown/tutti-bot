# 13 · Be remembered by a bot

> **Runtime:** ~2:05 · **Audience:** Tutti Bot owners · **Prerequisites:** Signed in; an active bot with a chat

**Video:** [13-be-remembered-by-a-bot.mp4](13-be-remembered-by-a-bot.mp4) · [Slides](slides.html) · **Audio:** [13-be-remembered-by-a-bot.mp3](13-be-remembered-by-a-bot.mp3) · **Transcript:** [script.md](script.md) · **Timed run sheet:** [run-sheet.md](run-sheet.md)

## Why this video exists
Show how a bot turns conversation into private, searchable memories, how an owner corrects one, and what stays available during a local embedding outage. All names and conversation content are synthetic.

## Learning objectives
By the end, the viewer can:
- Send a chat message and understand why a memory may appear after a quiet period.
- Find a bot’s saved memory and use the **Correct** control.
- Recover a correction after a failed save without losing the draft.
- Recognize incomplete recall during delayed local indexing.

## Key questions
| Question | What a strong answer includes |
|---|---|
| When is a message saved? | Immediately; extraction waits until the conversation has been quiet for ten minutes. |
| What is sent to the AI provider? | The thinking prompt can include recalled memory text; the local UI, database and vectors stay on the computer. |
| How is recall scoped? | RecallService searches the current bot’s memories and returns up to eight above the similarity floor. |
| What happens if Save correction fails? | The old memory is unchanged; the entered draft remains for retry. |
| What if the local embedding model is unavailable? | Chat and message saving continue; recall is incomplete until pending vectors are indexed. |

## Code / assets on screen
| File | What to show |
|---|---|
| `memories.png` | Actual Memories correction dialog captured from the synthetic Playwright journey. |
| `src/tutti-bot-web/projects/app/src/app/features/memories/memories-page/memories-page.html` | **Memories**, **Correct: …**, indexing banner and corrected badge. |
| `src/tutti-bot-web/projects/app/src/app/features/memories/correct-memory-dialog/correct-memory-dialog.html` | **Correct this memory**, **Memory**, **Save correction**, validation and retry feedback. |
| `src/tutti-bot-web/projects/app/src/app/features/memories/memories-api.ts` | Bot-scoped list, correction and delete API calls. |
| `src/TuttiBot.Host/Features/Memories/MemoryEndpoints.cs` | `GET` and `PUT /api/bots/{botId}/memories/{memoryId}` routes. |
| `src/TuttiBot.Application/Memory/ExtractionService.cs` and `ComparisonService.cs` | Ten-minute quiet period, extraction job and add/compare flow. |
| `src/TuttiBot.Application/Memory/RecallService.cs`, `RecallSection.cs` and `src/TuttiBot.Application/Think/ContextBuilder.cs` | Bot-scoped recall and prompt assembly. |
| `src/TuttiBot.Application/Memory/MemoryService.cs`, `EmbeddingStatusSource.cs` and `DeferredIndexer.cs` | Correction, pending count and catch-up indexing. |
| `tests/e2e/journeys/memory-correct.spec.ts` and `deferred-indexing.spec.ts` | Synthetic correction recovery and outage/catch-up journeys. |
| `docs/video/assets/port-of-spain.mp3` | Supplied original soca music bed. |

## Run sheet
See [run-sheet.md](run-sheet.md) for generated shot timings.

## Demo commands
Run the correction and delayed-indexing journeys against the local test host and Tutti double:

```powershell
npx --no-install playwright test --config=tools/video/capture.config.mjs --project=journeys memory-correct.spec.ts deferred-indexing.spec.ts
```

No live Tutti instance is used. Scout, Ana and the preference are synthetic.

## Pitfalls
A saved chat message is not immediately a saved memory: extraction waits for ten quiet minutes and can fail or be retried. Recalled memory text is included in prompts sent to the AI provider. If the local embedding model is unavailable, a bot can still answer but may answer without relevant memories; check **Health** and **Memories** for the delayed count. A correction replaces the text and vector when the model is available; during an outage it is kept without a vector and indexed later.

## References
- `docs/journeys.md`, “Be remembered by a bot”.
- `docs/issues/242-backend-deferred-memory-indexing.md` and `docs/specs/L2.md`, L2-015, L2-016, L2-017, L2-018, L2-019 and L2-064.
- `docs/architecture.md`, sections 2, 5, 6 and 10.
- `docs/detailed-designs/memory/remember/README.md` and `tests.md`.
- `docs/detailed-designs/memory/recall-and-manage/README.md` and `tests.md`.
- `src/TuttiBot.Application/Memory/` and `src/TuttiBot.Host/Features/Memories/`.
- `tests/e2e/journeys/memory-correct.spec.ts` and `deferred-indexing.spec.ts`.
