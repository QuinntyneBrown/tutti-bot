# 104 Embed memories on this computer

**Status:** Completed

**Type:** Slice

**Journey:** Be remembered by a bot

**Effort:** 1

## Goal

Text is embedded locally with all-MiniLM-L6-v2.

## Links

- Parent epic [013 — Be remembered by a bot](013-be-remembered-by-a-bot.md).
- Depends on [103](103-extract-memories-after-a-chat-goes-quiet.md).
- Requirements: [L2](../specs/L2.md) L2-018 AC1, AC2, AC3.
- Design: [design: memory/remember](../detailed-designs/memory/remember/README.md), [ADR 0013](../adr/0013-channels-whatsapp-and-email.md).
- Mocks: none named; this item adds no new screen state.

## Files likely to change

- `src/TuttiBot.Infrastructure/Embeddings/OnnxEmbeddingModel.cs` (new)
- `src/TuttiBot.Infrastructure/Embeddings/WordPieceTokenizer.cs` (new)
- `src/TuttiBot.Infrastructure/Embeddings/EmbeddingsModule.cs` (new)
- `src/TuttiBot.Infrastructure/TuttiBot.Infrastructure.csproj`
- `tests/TuttiBot.Infrastructure.Tests/EmbeddingModelTests.cs` (new)

## Acceptance test to write first

- File: `tests/TuttiBot.Infrastructure.Tests/EmbeddingModelTests.cs`
- Test: `Close_sentences_score_higher_than_unrelated_ones_without_a_network`
- Expected failure before the change: there is no adapter.

## Cases

- Page objects: none; checked at the code or host boundary.
- Success: Vectors are 384 numbers, the same for the same text.
- Failure: A missing or altered model file raises a plain reason.
- Recovery: After `npm ci` restores the file, the next call works.

## Acceptance criteria

- [x] The test above was seen to fail for that reason and now passes.
- [x] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [x] L2-018 AC1: Given a new memory, when it is stored, then it has a bot ID, text, vector, embedding model name, type (fact, preference or decision), source message IDs and created and updated times.
- [x] L2-018 AC2: Given indexing runs, when network traffic is observed, then the embedding step sends nothing off the laptop.
- [x] L2-018 AC3: Given the model file's digest does not match, when the host starts, then the model is not loaded and indexing is reported unavailable.
- [x] `npm ci` and `npm test` pass (run where IPv6 is absent, so the two IPv6 cases of `StartFailureTests` could not run).
- [x] The change is UTF-8 text, tests included, with no binary file. It is 28 KiB: it was committed directly, so the 24 KiB limit for patches passed between jobs was not needed.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
