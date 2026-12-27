# 164 Hold a meeting with two bots

**Status:** Open

**Type:** Slice

**Journey:** Hold a meeting with bots

**Effort:** 1

## Goal

The owner starts a meeting and the bots answer one at a time, each from only its own private data.

## Links

- Parent epic [042 — Hold a meeting with bots](042-hold-a-meeting-with-bots.md).
- Depends on [106](106-recall-only-this-bots-memories.md), [130](130-keep-shared-contacts-that-every-bot-can-read.md), [136](136-set-steps-daily-calls-and-approval-lifetime-for-a-bot.md).
- Requirements: [L2](../specs/L2.md) L2-025 AC1, AC7.
- Design: [design: records/meetings](../detailed-designs/records/meetings/README.md).
- Mocks: none named; this item adds no new screen state.

## Files likely to change

- `src/TuttiBot.Domain/Meetings/Meeting.cs` (new)
- `src/TuttiBot.Application/Meetings/MeetingService.cs` (new)
- `src/TuttiBot.Application/Meetings/MeetingTurn.cs` (new)
- `src/TuttiBot.Application/Meetings/MeetingPartHandler.cs` (new)
- `src/TuttiBot.Application/Meetings/IMeetingStore.cs` (new)
- `src/TuttiBot.Application/Meetings/MeetingsModule.cs` (new)
- `src/TuttiBot.Infrastructure/Data/SqliteMeetingStore.cs` (new)
- `src/TuttiBot.Infrastructure/Data/SqliteMeetingStoreModule.cs` (new)
- `src/TuttiBot.Infrastructure/Data/Migrations/ (a new migration)`
- `src/TuttiBot.Host/Features/Meetings/MeetingEndpoints.cs` (new)
- `tests/TuttiBot.Host.Tests/MeetingTests.cs` (new)

## Acceptance test to write first

- File: `tests/TuttiBot.Host.Tests/MeetingTests.cs`
- Test: `Two_bots_answer_in_turn_with_only_their_own_private_data`
- Expected failure before the change: there is no meeting route.

## Cases

- Page objects: none; checked at the code or host boundary.
- Success: Each turn's prompt holds that bot's data and the transcript, and replies are saved in order.
- Failure: A part with hostile text cannot act; one bot's memories never enter the other's prompt.
- Recovery: A restart mid-meeting continues with the next part and repeats none.

## Acceptance criteria

- [ ] The test above was seen to fail for that reason and now passes.
- [ ] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [ ] L2-025 AC1: Given the owner starts a meeting with two bots, when a message is sent, then the bots answer one at a time, and each turn uses only that bot's private data and the transcript.
- [ ] L2-025 AC7: Given any bot, when it reads minutes, then all minutes are available to it.
- [ ] `npm ci` and `npm test` pass.
- [ ] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
