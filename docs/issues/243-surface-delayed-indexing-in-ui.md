# 243 Surface delayed indexing count and incomplete recall in UI

**Status:** Completed

**Type:** Slice

**Journey:** Correct a memory

**Effort:** 0.5

## Goal

Expose embedding availability and pending count on `/api/health`, show delayed-indexing and incomplete-recall status on Health and Memories screens, and verify end-to-end catch-up when the model returns.

## Links

- [L2-015](../specs/L2.md#l2-015-save-every-message)
- [L2-018](../specs/L2.md#l2-018-store-memories-with-local-vectors)
- [L2-019](../specs/L2.md#l2-019-recall-before-the-model-is-called)
- [L2-021](../specs/L2.md#l2-021-view-and-correct-memories)
- [L2-064](../specs/L2.md#l2-064-failure-embedding-model-unavailable)
- [L2-072](../specs/L2.md#l2-072-the-tests-that-matter-most)

## Acceptance criteria

- [x] L2-064 AC3 — Given the embedding model is unavailable, when Health or Memories is opened, then the UI shows that indexing is delayed and recall is incomplete with the pending item count.
- [x] L2-021 AC3 — Given the model is unavailable, when the owner corrects a memory, then it saves without a vector and counts toward pending indexing until caught up.
- [x] L2-064 AC4 — All controls remain accessible and responsive across viewport widths in both themes.

## Definition of done

- [x] Check requirements and trace coverage.
- [x] Verify journey mapping.
- [x] Check affected Magic Patterns states — uses existing `<tutti-inline-message>` and `<tutti-fact>` patterns.
- [x] Check HTML mocks in both themes.
- [x] Verify component and token reuse — `@tutti/components` tokens only.
- [x] Review detailed design.
- [x] Demonstrate a failing acceptance test, implement and run npm test.
- [x] Update requirements, issue and epic.

## Notes

Adds a `POST /embedding` control route on `TuttiBot.TestHost` to toggle `FakeEmbeddingModel.Available` and trigger `DeferredIndexer.IndexPending()` during E2E verification.

Verified: style lint (3/3), `build:journeys`, `TuttiBot.Architecture.Tests` (39/39), and Playwright E2E `deferred-indexing.spec.ts` (1/1), `health.spec.ts` (1/1), & `memory-correct.spec.ts` (1/1).
