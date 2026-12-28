# 132 Wake follow-up bots for birthdays and renewals

**Status:** Completed

**Type:** Slice

**Journey:** Be reminded of follow-ups

**Effort:** 0.5

## Goal

A follow-up bot is woken once for each due event.

## Links

- Parent epic [024 — Be reminded of follow-ups](024-be-reminded-of-follow-ups.md).
- Depends on [131](131-keep-entities-and-life-events-and-ask-before-deleting.md).
- Requirements: [L2](../specs/L2.md) L2-005 AC4; L2-023 AC4.
- Design: [design: records/shared-records](../detailed-designs/records/shared-records/README.md), [design: wake-cycle/detect-changes](../detailed-designs/wake-cycle/detect-changes/README.md).
- Mocks: none named; this item adds no new screen state.

## Files likely to change

- `src/TuttiBot.Application/Records/FollowUpCheck.cs` (new)
- `src/TuttiBot.Application/Records/IFollowUpStore.cs` (new)
- `src/TuttiBot.Infrastructure/Data/SqliteFollowUpStore.cs` (new)
- `src/TuttiBot.Infrastructure/Data/SqliteFollowUpStoreModule.cs` (new)
- `src/TuttiBot.Application/Records/RecordsModule.cs`
- `tests/TuttiBot.Host.Tests/FollowUpTests.cs` (new)

## Acceptance test to write first

- File: `tests/TuttiBot.Host.Tests/FollowUpTests.cs`
- Test: `A_due_birthday_wakes_each_follow_up_bot_once_a_year`
- Expected failure before the change: no check exists.

## Cases

- Page objects: none; checked at the code or host boundary.
- Success: Within the lead time each chosen bot reminds the owner.
- Failure: A bot that does not follow up is not woken; 29 February is reminded in other years.
- Recovery: A restart does not remind twice.

## Acceptance criteria

- [x] The test above was seen to fail for that reason and now passes.
- [x] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [x] L2-023 AC4: Given a follow-up date on a shared record, when it falls due, then the bots assigned to follow it up are woken.
- [x] L2-005 AC4 (follow-up): Given a follow-up date or watchlist recheck time at or before now, when the check runs, then it is reported once until it is rescheduled or closed.
- [x] `npm ci` and `npm test` pass (run where IPv6 is absent, so the two IPv6 cases of `StartFailureTests` could not run).
- [x] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
