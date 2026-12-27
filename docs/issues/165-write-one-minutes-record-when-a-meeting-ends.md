# 165 Write one minutes record when a meeting ends

**Status:** Open

**Type:** Slice

**Journey:** Hold a meeting with bots

**Effort:** 1

## Goal

Ending a meeting produces exactly one minutes record that every bot can read.

## Links

- Parent epic [042 — Hold a meeting with bots](042-hold-a-meeting-with-bots.md).
- Depends on [147](147-retry-once-and-tell-the-owner-when-an-answer-stays-unusable.md), [163](163-confirm-details-from-untrusted-sources-before-they-are-trusted.md), [164](164-hold-a-meeting-with-two-bots.md).
- Requirements: [L2](../specs/L2.md) L2-025 AC2, AC6, AC7.
- Design: [design: records/meetings](../detailed-designs/records/meetings/README.md).
- Mocks: none named; this item adds no new screen state.

## Files likely to change

- `src/TuttiBot.Application/Meetings/MinutesWriter.cs` (new)
- `src/TuttiBot.Application/Meetings/MinutesResultHandler.cs` (new)
- `src/TuttiBot.Application/Meetings/TranscriptParts.cs` (new)
- `src/TuttiBot.Application/Records/RecordQueryCatalog.cs`
- `src/TuttiBot.Application/Meetings/MeetingsModule.cs`
- `src/TuttiBot.Infrastructure/Data/SqliteMeetingStore.cs`
- `src/TuttiBot.Host/Features/Meetings/MeetingEndpoints.cs`
- `tests/TuttiBot.Host.Tests/MinutesTests.cs` (new)

## Acceptance test to write first

- File: `tests/TuttiBot.Host.Tests/MinutesTests.cs`
- Test: `Ending_a_meeting_writes_one_minutes_record_from_the_whole_transcript`
- Expected failure before the change: a meeting cannot be ended.

## Cases

- Page objects: none; checked at the code or host boundary.
- Success: Minutes list participants and date; `minutes.list` returns them to any bot.
- Failure: A transcript over the budget is split into ordered parts and none is left out.
- Recovery: A restart while ending writes no second record.

## Acceptance criteria

- [ ] The test above was seen to fail for that reason and now passes.
- [ ] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [ ] L2-025 AC2: Given the owner ends the meeting, when processing completes, then exactly one minutes record exists and lists the participants and date.
- [ ] L2-025 AC6: Given a transcript longer than the prompt budget, when minutes and extraction run, then it is split into ordered parts that each fit, and no part is left out.
- [ ] L2-025 AC7: Given any bot, when it reads minutes, then all minutes are available to it.
- [ ] `npm ci` and `npm test` pass.
- [ ] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
