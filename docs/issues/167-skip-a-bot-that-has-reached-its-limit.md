# 167 Skip a bot that has reached its limit

**Status:** Open

**Type:** Slice

**Journey:** Hold a meeting with bots

**Effort:** 0.5

## Goal

A limited bot is skipped with a visible reason and the meeting continues.

## Links

- Parent epic [042 — Hold a meeting with bots](042-hold-a-meeting-with-bots.md).
- Depends on [166](166-remember-a-meeting-separately-for-each-bot.md).
- Requirements: [L2](../specs/L2.md) L2-025 AC4.
- Design: [design: records/meetings](../detailed-designs/records/meetings/README.md).
- Mocks: [meetings/skipped](../mocks/pages/meetings/skipped.html).

## Files likely to change

- `src/TuttiBot.Application/Meetings/MeetingService.cs`
- `src/TuttiBot.Application/Meetings/MeetingPartHandler.cs`
- `src/TuttiBot.Host/Features/Meetings/MeetingEndpoints.cs`
- `tests/TuttiBot.Host.Tests/MeetingLimitTests.cs` (new)

## Acceptance test to write first

- File: `tests/TuttiBot.Host.Tests/MeetingLimitTests.cs`
- Test: `A_bot_at_its_limit_is_skipped_with_a_reason`
- Expected failure before the change: its turn is sent anyway.

## Cases

- Page objects: none; checked at the code or host boundary.
- Success: The others answer and the minutes are written.
- Failure: A failed part keeps the earlier parts and shows its reason.
- Recovery: A restart does not retry the skipped turn.

## Acceptance criteria

- [ ] The test above was seen to fail for that reason and now passes.
- [ ] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [ ] L2-025 AC4: Given a bot reaches a limit during a meeting, when its turn comes, then it is skipped with a visible reason.
- [ ] The screen matches the named mock states and passes the accessibility check in both themes.
- [ ] `npm ci` and `npm test` pass.
- [ ] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
