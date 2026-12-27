# 180 Catch up after memory indexing fails

**Status:** Open

**Type:** Slice

**Journey:** Catch up after memory indexing fails

**Effort:** 0.5

## Goal

Without the model, chat works and missing embeddings are filled later.

## Links

- Parent epic [051 — Catch up after memory indexing fails](051-catch-up-after-memory-indexing-fails.md).
- Depends on [106](106-recall-only-this-bots-memories.md).
- Requirements: [L2](../specs/L2.md) L2-015 AC2; L2-019 AC3; L2-021 AC3; L2-064 AC1, AC2, AC3, AC4; L2-072 AC3.
- Design: [design: memory/remember](../detailed-designs/memory/remember/README.md), [design: platform/recovery](../detailed-designs/platform/recovery/README.md).
- Mocks: [health/embedding-down](../mocks/pages/health/embedding-down.html), [health/catching-up](../mocks/pages/health/catching-up.html), [memories/embedding-down](../mocks/pages/memories/embedding-down.html), [memories/indexing-later](../mocks/pages/memories/indexing-later.html), [memories/extraction-failed](../mocks/pages/memories/extraction-failed.html), [chat/embedding-down](../mocks/pages/chat/embedding-down.html), [bots/embedding-down](../mocks/pages/bots/embedding-down.html).

## Files likely to change

- `src/TuttiBot.Application/Memory/EmbeddingCatchUp.cs` (new)
- `src/TuttiBot.Application/Memory/RecallService.cs`
- `src/TuttiBot.Host/Background/EmbeddingCatchUpService.cs` (new)
- `src/TuttiBot.Host/Background/EmbeddingCatchUpServiceModule.cs` (new)
- `src/TuttiBot.Host/Features/Health/EmbeddingHealth.cs` (new)
- `tests/TuttiBot.Host.Tests/EmbeddingUnavailableTests.cs` (new)

## Acceptance test to write first

- File: `tests/TuttiBot.Host.Tests/EmbeddingUnavailableTests.cs`
- Test: `Without_the_model_the_bot_still_answers_and_later_indexes`
- Expected failure before the change: the wake-up fails.

## Cases

- Page objects: none; checked at the code or host boundary.
- Success: When the model returns, unindexed memories are indexed once.
- Failure: While unavailable, replies still arrive and health says why.
- Recovery: A restart continues with what is still missing.

## Acceptance criteria

- [ ] The test above was seen to fail for that reason and now passes.
- [ ] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [ ] L2-019 AC3: Given the embedding model is unavailable, when a step runs, then it runs without recalled memories and the UI shows that recall is unavailable.
- [ ] L2-064 AC1: Given the model cannot load, when messages arrive, then they are saved and chat still works.
- [ ] L2-064 AC2: Given the model becomes available, when the indexer runs, then every pending message and memory is indexed once.
- [ ] L2-064 AC3: Given the outage, when the UI is opened, then it says indexing is delayed and how many items wait.
- [ ] L2-064 AC4: The screens this item changes are usable at 360, 576, 768, 992 and 1200 px, with no sideways scroll or clipped control.
- [ ] L2-015 AC2: Given the embedding model is unavailable, when a message arrives, then it is saved and marked for later indexing.
- [ ] L2-021 AC3: Given the embedding model is unavailable, when the owner corrects a memory, then the old vector is removed and the memory is indexed later.
- [ ] L2-072 AC3 (embedding unavailable): Given each of the six rows of the failure table, when its test runs, then the stated behaviour is observed.
- [ ] The screen matches the named mock states and passes the accessibility check in both themes.
- [ ] `npm ci` and `npm test` pass.
- [ ] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

This is the "embedding unavailable" failure row. Mark it `FailureRow`.

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
