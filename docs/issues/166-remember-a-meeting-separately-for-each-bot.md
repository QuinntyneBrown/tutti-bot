# 166 Remember a meeting separately for each bot

**Status:** Open

**Type:** Slice

**Journey:** Hold a meeting with bots

**Effort:** 0.5

## Goal

Each participant extracts its own memories from the whole transcript.

## Links

- Parent epic [042 — Hold a meeting with bots](042-hold-a-meeting-with-bots.md).
- Depends on [107](107-never-recall-a-deleted-memory.md), [165](165-write-one-minutes-record-when-a-meeting-ends.md).
- Requirements: [L2](../specs/L2.md) L2-025 AC3, AC5.
- Design: [design: records/meetings](../detailed-designs/records/meetings/README.md), [design: memory/remember](../detailed-designs/memory/remember/README.md).
- Mocks: none named; this item adds no new screen state.

## Files likely to change

- `src/TuttiBot.Application/Meetings/MeetingExtraction.cs` (new)
- `src/TuttiBot.Application/Memory/ExtractionService.cs`
- `src/TuttiBot.Application/Meetings/MinutesResultHandler.cs`
- `tests/TuttiBot.Host.Tests/MeetingMemoryTests.cs` (new)

## Acceptance test to write first

- File: `tests/TuttiBot.Host.Tests/MeetingMemoryTests.cs`
- Test: `Three_participants_each_get_memories_and_deleting_one_copy_keeps_the_others`
- Expected failure before the change: no extraction follows a meeting.

## Cases

- Page objects: none; checked at the code or host boundary.
- Success: Three bots each hold their own copy of a fact.
- Failure: Deleting one bot's copy leaves the others.
- Recovery: A restart during processing finishes without duplicates.

## Acceptance criteria

- [ ] The test above was seen to fail for that reason and now passes.
- [ ] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [ ] L2-025 AC3: Given three participants, when processing completes, then each has its own memories extracted from the whole transcript, and deleting one bot's copy leaves the others.
- [ ] L2-025 AC5: Given a restart during processing, when the host starts, then processing finishes without a second minutes record or duplicate memories.
- [ ] `npm ci` and `npm test` pass.
- [ ] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
