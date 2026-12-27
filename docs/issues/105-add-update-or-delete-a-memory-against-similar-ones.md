# 105 Add, update or delete a memory against similar ones

**Status:** Open

**Type:** Slice

**Journey:** Be remembered by a bot

**Effort:** 1

## Goal

A corrected fact replaces the old one and keeps its history.

## Links

- Parent epic [013 — Be remembered by a bot](013-be-remembered-by-a-bot.md).
- Depends on [104](104-embed-memories-on-this-computer.md).
- Requirements: [L2](../specs/L2.md) L2-017 AC1, AC2, AC3, AC4, AC5.
- Design: [design: memory/remember](../detailed-designs/memory/remember/README.md).
- Mocks: none named; this item adds no new screen state.

## Files likely to change

- `src/TuttiBot.Application/Memory/ComparisonApplier.cs` (new)
- `src/TuttiBot.Application/Memory/ExtractionPrompt.cs`
- `src/TuttiBot.Application/Memory/ExtractionResultHandler.cs`
- `src/TuttiBot.Infrastructure/Data/SqliteMemoryStore.cs`
- `tests/TuttiBot.Host.Tests/ComparisonTests.cs` (new)

## Acceptance test to write first

- File: `tests/TuttiBot.Host.Tests/ComparisonTests.cs`
- Test: `A_newer_fact_updates_the_memory_and_keeps_the_old_text`
- Expected failure before the change: every fact is added.

## Cases

- Page objects: none; checked at the code or host boundary.
- Success: Add, update, delete and ignore each change the store as scripted.
- Failure: A memory ID of another bot or one not offered is rejected; an older or bot-sourced item never changes an owner-corrected memory.
- Recovery: Applying the same result twice changes nothing more.

## Acceptance criteria

- [ ] The test above was seen to fail for that reason and now passes.
- [ ] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [ ] L2-017 AC1: Given an item with no similar memory, when compared, then it is added.
- [ ] L2-017 AC2: Given an item that contradicts a memory, when compared, then that memory is replaced and its new source and date are recorded.
- [ ] L2-017 AC3: Given an item that says nothing new, when compared, then nothing changes.
- [ ] L2-017 AC4: Given a decision that names a memory ID of another bot or none that was offered, when applied, then it is rejected.
- [ ] L2-017 AC5: Given an owner-corrected memory, when an older or bot-sourced item contradicts it, then it is unchanged.
- [ ] `npm ci` and `npm test` pass.
- [ ] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
