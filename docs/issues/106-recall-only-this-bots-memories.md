# 106 Recall only this bot's memories

**Status:** Completed

**Type:** Slice

**Journey:** Be remembered by a bot

**Effort:** 1

## Goal

One bot can never recall another bot's memories (key test 3).

## Links

- Parent epic [013 — Be remembered by a bot](013-be-remembered-by-a-bot.md).
- Depends on [105](105-add-update-or-delete-a-memory-against-similar-ones.md).
- Requirements: [L2](../specs/L2.md) L2-019 AC1, AC2; L2-020 AC1, AC2, AC3; L2-072 AC2.
- Design: [design: memory/recall-and-manage](../detailed-designs/memory/recall-and-manage/README.md).
- Mocks: none named; this item adds no new screen state.

## Files likely to change

- `src/TuttiBot.Application/Memory/RecallService.cs` (new)
- `src/TuttiBot.Application/Bots/BotScope.cs`
- `src/TuttiBot.Application/Memory/RecallSection.cs` (new)
- `src/TuttiBot.Application/Memory/MemoryModule.cs`
- `src/TuttiBot.Infrastructure/Data/SqliteMemoryStore.cs`
- `tests/TuttiBot.Host.Tests/MemoryIsolationTests.cs` (new)

## Acceptance test to write first

- File: `tests/TuttiBot.Host.Tests/MemoryIsolationTests.cs`
- Test: `One_bot_cannot_recall_another_bots_memories`
- Expected failure before the change: nothing is recalled, so the positive half fails.

## Cases

- Page objects: none; checked at the code or host boundary.
- Success: A new message recalls up to 8 matching memories of this bot into the prompt.
- Failure: The same words asked of another bot recall nothing; shared records are not memories.
- Recovery: A restart gives the same recall.

## Acceptance criteria

- [x] The test above was seen to fail for that reason and now passes.
- [x] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [x] L2-019 AC1: Given more than 8 relevant memories, when a prompt is built, then at most 8 are included, most similar first.
- [x] L2-019 AC2: Given no memory above the similarity floor, when recalled, then none is included.
- [x] L2-020 AC1: Given bots A and B with near-identical memories, when A recalls, then only A's memories are returned.
- [x] L2-020 AC2: Given a model answer that contains B's ID or memory IDs, when A's actions are processed, then nothing of B's is read or changed.
- [x] L2-020 AC3: Given the MemoryService interface, when it is reviewed by an architecture test, then no recall method takes a bot ID from model output or request bodies.
- [x] L2-072 AC2 (test 3): Given the six tests, when run, then each passes: no model call on an unchanged heartbeat; no handler without a matching approval; no cross-bot recall; no loss or duplicate over restarts; no outside action from a hostile page; no recall after deletion.
- [x] `npm ci` and `npm test` pass (run where IPv6 is absent, so the two IPv6 cases of `StartFailureTests` could not run).
- [x] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

This is key test 3 of architecture section 11. Mark it `KeyTest`.

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
