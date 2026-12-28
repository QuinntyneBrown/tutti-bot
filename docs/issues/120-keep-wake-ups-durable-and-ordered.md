# 120 Keep wake-ups durable and ordered

**Status:** Completed

**Type:** Slice

**Journey:** Resume after a restart

**Effort:** 1

## Goal

Saved wake-ups run one at a time per bot and survive a stop.

## Links

- Parent epic [019 — Resume after a restart](019-resume-after-a-restart.md).
- Depends on [062](062-build-the-prompt-from-separate-sections-with-a-budget.md).
- Requirements: [L2](../specs/L2.md) L2-007 AC1, AC2, AC3, AC4; L2-013 AC2; L2-057 AC2.
- Design: [design: wake-cycle/run-wake-ups](../detailed-designs/wake-cycle/run-wake-ups/README.md), [design: platform/recovery](../detailed-designs/platform/recovery/README.md).
- Mocks: none named; this item adds no new screen state.

## Files likely to change

- `src/TuttiBot.Application/Wake/WakeQueue.cs`
- `src/TuttiBot.Application/Wake/WakeUpHandler.cs`
- `tests/TuttiBot.Host.Tests/WakeQueueTests.cs` (new)

## Acceptance test to write first

- File: `tests/TuttiBot.Host.Tests/WakeQueueTests.cs`
- Test: `Saved_wake_ups_are_queued_in_saved_order_at_start`
- Expected failure before the change: order and isolation are not asserted and may not hold.

## Cases

- Page objects: none; checked at the code or host boundary.
- Success: Two bots run independently; one bot's second waits.
- Failure: A handler that throws leaves the wake-up to retry and others run.
- Recovery: A crash before done leaves it to be handled without repeating saved actions.

## Acceptance criteria

- [x] The test above passes; the order held before, so it did not fail. `A_wake_up_that_failed_is_tried_again_and_holds_up_no_other` failed first, because only a restart tried again.
- [x] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [x] L2-007 AC1: Given a wake-up, when it is raised, then it is saved before it enters the channel.
- [x] L2-007 AC2: Given a handled wake-up, when handling ends, then it is marked done; a crash before that leaves it to be handled after restart without repeating any saved action.
- [x] L2-007 AC3: Given two wake-ups for one bot, when the first is running, then the second waits; wake-ups of different bots run independently.
- [x] L2-007 AC4: Given unhandled wake-ups in the table at start, when the host starts, then each is queued in the order it was saved.
- [x] L2-013 AC2: Given no other change, when a message arrives, then the bot still wakes.
- [x] L2-057 AC2 (missed wake-ups): Given the owner signs in, when the start completes, then the host and sidecar run and missed wake-ups are handled once.
- [x] `npm ci` and `npm test` pass (run where IPv6 is absent, so the two IPv6 cases of `StartFailureTests` could not run).
- [x] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
