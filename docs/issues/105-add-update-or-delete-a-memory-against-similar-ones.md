# 105 Add, update or delete a memory against similar ones

**Status:** Completed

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
- Success: Add, replace and ignore each (architecture section 6 has no delete, see ADR 0024) change the store as scripted.
- Failure: A memory ID of another bot or one not offered is rejected; an older or bot-sourced item never changes an owner-corrected memory.
- Recovery: Applying the same result twice changes nothing more.

## Acceptance criteria

- [x] The test above was seen to fail for that reason and now passes.
- [x] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [x] L2-017 AC1: Given an item with no similar memory, when compared, then it is added.
- [x] L2-017 AC2: Given an item that contradicts a memory, when compared, then that memory is replaced and its new source and date are recorded.
- [x] L2-017 AC3: Given an item that says nothing new, when compared, then nothing changes.
- [x] L2-017 AC4: Given a decision that names a memory ID of another bot or none that was offered, when applied, then it is rejected.
- [x] L2-017 AC5: Given an owner-corrected memory, when an older or bot-sourced item contradicts it, then it is unchanged.
- [x] `npm ci` and `npm test` pass (run where IPv6 is absent, so the two IPv6 cases of `StartFailureTests` could not run).
- [x] The change is UTF-8 text, tests included, with no binary file. It is 46 KiB: it was committed directly, so the 24 KiB limit for patches passed between jobs was not needed.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
