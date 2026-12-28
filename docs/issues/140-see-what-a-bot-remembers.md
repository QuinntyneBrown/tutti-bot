# 140 See what a bot remembers

**Status:** Completed

**Type:** Slice

**Journey:** Correct a memory

**Effort:** 1

## Goal

The memory screen lists memories with type, source and times, 50 a page.

## Links

- Parent epic [028 — Correct a memory](028-correct-a-memory.md).
- Depends on [107](107-never-recall-a-deleted-memory.md).
- Requirements: [L2](../specs/L2.md) L2-020 AC4; L2-021 AC1, AC5.
- Design: [design: memory/recall-and-manage](../detailed-designs/memory/recall-and-manage/README.md), [design system: list](../design-system/components/list.html), [design system: pagination](../design-system/components/pagination.html).
- Mocks: [memories/default](../mocks/pages/memories/default.html), [memories/loading](../mocks/pages/memories/loading.html), [memories/empty](../mocks/pages/memories/empty.html), [memories/error](../mocks/pages/memories/error.html), [memories/offline](../mocks/pages/memories/offline.html), [memories/focus](../mocks/pages/memories/focus.html).

## Files likely to change

- `src/TuttiBot.Host/Features/Memories/MemoryEndpoints.cs`
- `src/TuttiBot.Application/Memory/MemoryService.cs`
- `src/tutti-bot-web/projects/app/src/app/features/memories/memories-page/memories-page.ts`
- `src/tutti-bot-web/projects/app/src/app/features/memories/memories-page/memories-page.html`
- `src/tutti-bot-web/projects/app/src/app/features/memories/memories-page/memories-page.scss`
- `src/tutti-bot-web/projects/app/src/app/features/memories/memories-api.ts` (new)
- `src/tutti-bot-web/projects/app/src/app/features/memories/memories.routes.ts`
- `tests/e2e/pages/memories-page.ts` (new)
- `tests/TuttiBot.Host.Tests/MemoryListTests.cs` (new)
- `tests/e2e/journeys/memories.spec.ts` (new)

## Acceptance test to write first

- File: `tests/TuttiBot.Host.Tests/MemoryListTests.cs`
- Test: `Another_bots_memory_id_answers_404`
- Expected failure before the change: there is no memory route.

## Cases

- Page objects: `memories-page.ts`.
- Success: `MemoriesPage` shows each memory with its source.
- Failure: A failed load offers Try again.
- Recovery: Try again loads once.

## Acceptance criteria

- [x] The test above was seen to fail with 405, as only the delete route of 107 was there, and now passes.
- [x] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [x] L2-021 AC1: Given a bot with memories, when the owner opens them, then each shows text, type, source, created and updated times, a page at a time of 50.
- [x] L2-021 AC5: The screens this item changes are usable at 360, 576, 768, 992 and 1200 px, with no sideways scroll or clipped control.
- [x] L2-020 AC4: Given an owner API request for A's memory with a memory ID of B, when it is made, then the answer is 404.
- [x] The screen matches the named mock states and passes the accessibility check in both themes.
- [x] `npm ci` and `npm test` pass (run where IPv6 is absent, so the two IPv6 cases of `StartFailureTests` could not run).
- [x] The change is UTF-8 text, tests included, with no binary file. It is 45 KiB: it was committed directly, so the 24 KiB limit for patches passed between jobs was not needed.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
