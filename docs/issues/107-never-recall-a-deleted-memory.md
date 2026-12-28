# 107 Never recall a deleted memory

**Status:** Completed

**Type:** Slice

**Journey:** Be remembered by a bot

**Effort:** 1

## Goal

A deleted memory is not recalled and not learned again (key test 6).

## Links

- Parent epic [013 — Be remembered by a bot](013-be-remembered-by-a-bot.md).
- Depends on [106](106-recall-only-this-bots-memories.md).
- Requirements: [L2](../specs/L2.md) L2-022 AC1, AC2, AC4; L2-072 AC2.
- Design: [design: memory/recall-and-manage](../detailed-designs/memory/recall-and-manage/README.md).
- Mocks: none named; this item adds no new screen state.

## Files likely to change

- `src/TuttiBot.Application/Memory/MemoryService.cs` (new)
- `src/TuttiBot.Infrastructure/Data/SqliteMemoryStore.cs`
- `src/TuttiBot.Host/Features/Memories/MemoryEndpoints.cs` (new)
- `src/TuttiBot.Application/Memory/ExtractionService.cs`
- `src/TuttiBot.Application/Think/RecentMessagesSection.cs`
- `tests/TuttiBot.Host.Tests/DeletedMemoryTests.cs` (new)

## Acceptance test to write first

- File: `tests/TuttiBot.Host.Tests/DeletedMemoryTests.cs`
- Test: `A_deleted_memory_is_not_recalled`
- Expected failure before the change: there is no delete.

## Cases

- Page objects: none; checked at the code or host boundary.
- Success: After deletion, recall, recent messages and later extraction no longer bring it back.
- Failure: Deleting an already deleted memory answers not found and changes nothing.
- Recovery: A restart, and an extraction that was running during the delete, do not restore it.

## Acceptance criteria

- [x] The test above was seen to fail for that reason and now passes.
- [x] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [x] L2-022 AC1: Given a memory, when the owner confirms deletion, then its text and vector are erased and the next recall does not return it.
- [x] L2-022 AC2: Given the deleted memory's source messages, when extraction runs again or a prompt is built, then those messages are not used.
- [x] L2-022 AC4: Given a restart, when recall runs, then the memory is still absent.
- [x] L2-072 AC2 (test 6): Given the six tests, when run, then each passes: no model call on an unchanged heartbeat; no handler without a matching approval; no cross-bot recall; no loss or duplicate over restarts; no outside action from a hostile page; no recall after deletion.
- [x] `npm ci` and `npm test` pass (run where IPv6 is absent, so the two IPv6 cases of `StartFailureTests` could not run).
- [x] The change is UTF-8 text, tests included, with no binary file. It is 50 KiB: it was committed directly, so the 24 KiB limit for patches passed between jobs was not needed.

## Notes

This is key test 6 of architecture section 11. Mark it `KeyTest`.

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
