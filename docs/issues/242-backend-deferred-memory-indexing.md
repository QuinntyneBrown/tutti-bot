# 242 Implement backend deferred memory indexing catch-up and status reporting

**Status:** Completed

**Type:** Slice

**Journey:** Be remembered by a bot

**Effort:** 0.5

## Goal

When the local embedding model is unavailable (including a digest mismatch), keep saving messages and corrected memories with null vectors, report delayed indexing with the pending count via `/api/status`, and index every pending memory once when the model returns.

## Links

- [L2-015](../specs/L2.md#l2-015-save-every-message)
- [L2-018](../specs/L2.md#l2-018-store-memories-with-local-vectors)
- [L2-019](../specs/L2.md#l2-019-recall-before-the-model-is-called)
- [L2-064](../specs/L2.md#l2-064-failure-embedding-model-unavailable)
- [L2-072](../specs/L2.md#l2-072-the-tests-that-matter-most)

## Acceptance criteria

- [x] L2-015 AC2 & L2-064 AC1 — Given the embedding model is unavailable, when messages arrive, then they are saved and chat continues working.
- [x] L2-018 AC3 & L2-019 AC3 — Given a digest mismatch or unavailable model, when status is read, then indexing/recall is reported unavailable with the pending count.
- [x] L2-064 AC2 & L2-072 AC3 — Given memories were stored or corrected without vectors while unavailable, when the model becomes available and `DeferredIndexer` runs, then every pending memory is indexed once with a vector and model name.

## Definition of done

- [x] Check requirements and trace coverage.
- [x] Verify journey mapping.
- [ ] Check affected Magic Patterns states — N/A: backend indexing and status source (UI covered in #243).
- [ ] Check HTML mocks in both themes — N/A: no UI change in this slice.
- [ ] Verify component and token reuse — N/A: no UI change in this slice.
- [x] Review detailed design.
- [x] Demonstrate a failing acceptance test, implement and run npm test.
- [x] Update requirements, issue and epic.

## Notes

Adds `DeferredIndexer`, `EmbeddingStatusSource`, and `DeferredIndexingService`, plus `IMemoryStore.Unindexed`, `SetVector`, and `PendingIndexingCount`.

Verified: `TuttiBot.Architecture.Tests` (39/39), `DeferredIndexingTests` & `MemoryEditTests` (6/6).
