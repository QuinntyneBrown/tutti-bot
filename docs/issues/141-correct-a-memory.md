# 141 Correct a memory

**Status:** Completed

**Type:** Slice

**Journey:** Correct a memory

**Effort:** 1

## Goal

The owner corrects a memory and recall uses the new text.

## Links

- Parent epic [028 — Correct a memory](028-correct-a-memory.md).
- Depends on [140](140-see-what-a-bot-remembers.md).
- Requirements: [L2](../specs/L2.md) L2-021 AC2, AC4, AC5.
- Design: [design: memory/recall-and-manage](../detailed-designs/memory/recall-and-manage/README.md), [design system: dialog](../design-system/components/dialog.html).
- Mocks: [dialog correct-memory/default](../mocks/dialogs/correct-memory/default.html), [dialog correct-memory/invalid](../mocks/dialogs/correct-memory/invalid.html), [dialog correct-memory/busy](../mocks/dialogs/correct-memory/busy.html), [dialog correct-memory/failed](../mocks/dialogs/correct-memory/failed.html), [notice memories-toast/success](../mocks/notifications/memories-toast/success.html).

## Files likely to change

- `src/TuttiBot.Host/Features/Memories/MemoryEndpoints.cs`
- `src/TuttiBot.Application/Memory/MemoryService.cs`
- `src/TuttiBot.Infrastructure/Data/SqliteMemoryStore.cs`
- `src/tutti-bot-web/projects/app/src/app/features/memories/memories-page/memories-page.ts`
- `src/tutti-bot-web/projects/app/src/app/features/memories/memories-page/memories-page.html`
- `src/tutti-bot-web/projects/app/src/app/features/memories/memories-page/memories-page.scss`
- `src/tutti-bot-web/projects/app/src/app/features/memories/correct-memory-dialog/correct-memory-dialog.ts` (new)
- `src/tutti-bot-web/projects/app/src/app/features/memories/correct-memory-dialog/correct-memory-dialog.html` (new)
- `src/tutti-bot-web/projects/app/src/app/features/memories/correct-memory-dialog/correct-memory-dialog.scss` (new)
- `src/tutti-bot-web/projects/app/src/app/features/memories/memories-api.ts`
- `tests/e2e/pages/memories-page.ts`
- `tests/TuttiBot.Host.Tests/MemoryEditTests.cs` (new)
- `tests/e2e/journeys/memory-correct.spec.ts` (new)

## Acceptance test to write first

- File: `tests/TuttiBot.Host.Tests/MemoryEditTests.cs`
- Test: `A_corrected_memory_is_recalled_with_its_new_text`
- Expected failure before the change: there is no correction route.

## Cases

- Page objects: `memories-page.ts`.
- Success: `MemoriesPage.correct()` shows the new text, marked owner-corrected.
- Failure: An empty text leaves the memory unchanged.
- Recovery: A failed save keeps the dialog text.

## Acceptance criteria

- [x] The test above was seen to fail with 405, as there was no correction route, and now passes.
- [x] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [x] L2-021 AC2: Given the owner corrects a memory, when saved, then recall returns the new text, the vector is recomputed and it is marked owner-corrected.
- [x] L2-021 AC4: Given empty text, when saving, then the memory is unchanged.
- [x] L2-021 AC5: The screens this item changes are usable at 360, 576, 768, 992 and 1200 px, with no sideways scroll or clipped control.
- [x] The screen matches the named mock states and passes the accessibility check in both themes.
- [x] `npm ci` and `npm test` pass (run where IPv6 is absent, so the two IPv6 cases of `StartFailureTests` could not run).
- [x] The change is UTF-8 text, tests included, with no binary file. It is 32 KiB: it was committed directly, so the 24 KiB limit for patches passed between jobs was not needed.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
