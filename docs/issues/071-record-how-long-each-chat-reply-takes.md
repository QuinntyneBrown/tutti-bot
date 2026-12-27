# 071 Record how long each chat reply takes

**Status:** Open

**Type:** Slice

**Journey:** Ask a bot for work

**Effort:** 0.5

## Goal

Every reply records queue, run, host and total time.

## Links

- Parent epic [001 — Ask a bot for work](001-ask-a-bot-for-work.md).
- Depends on [070](070-say-why-no-reply-will-follow.md).
- Requirements: [L2](../specs/L2.md) L2-070 AC1, AC2.
- Design: [design: chat/chat-with-a-bot](../detailed-designs/chat/chat-with-a-bot/README.md), [ADR 0011](../adr/0011-schedules-limits-and-performance.md).
- Mocks: none named; this item adds no new screen state.

## Files likely to change

- `src/TuttiBot.Application/Chat/ReplyTiming.cs` (new)
- `src/TuttiBot.Application/Chat/IReplyTimingStore.cs` (new)
- `src/TuttiBot.Infrastructure/Data/SqliteReplyTimingStore.cs` (new)
- `src/TuttiBot.Infrastructure/Data/SqliteReplyTimingStoreModule.cs` (new)
- `src/TuttiBot.Application/Actions/MessageOwnerHandler.cs`
- `src/TuttiBot.Host/Features/Diagnostics/LatencyEndpoints.cs` (new)
- `tests/TuttiBot.Host.Tests/ReplyDelayTests.cs` (new)

## Acceptance test to write first

- File: `tests/TuttiBot.Host.Tests/ReplyDelayTests.cs`
- Test: `The_host_share_of_100_replies_is_at_most_one_second_at_the_95th_percentile`
- Expected failure before the change: no timing is recorded.

## Cases

- Page objects: none; checked at the code or host boundary.
- Success: `GET /api/diagnostics/latency` returns median and 95th percentile with 20 s and 60 s targets and "unmeasured".
- Failure: A reply whose job has no start time records the rest and is left out of queue figures.
- Recovery: A restart between reply and record records one timing.

## Acceptance criteria

- [ ] The test above was seen to fail for that reason and now passes.
- [ ] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [ ] L2-070 AC1: Given a chat reply, when delivered, then queue time, run time, host time and total are recorded.
- [ ] L2-070 AC2: Given the test double with no added delay, when 100 replies run, then the host's own share is at most 1 s at the 95th percentile.
- [ ] `npm ci` and `npm test` pass.
- [ ] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
