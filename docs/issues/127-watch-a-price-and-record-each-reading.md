# 127 Watch a price and record each reading

**Status:** Completed

**Type:** Slice

**Journey:** Watch a price or item

**Effort:** 1

## Goal

A bot rechecks a watched item on its interval and stores readings with time, currency and source.

## Links

- Parent epic [023 — Watch a price or item](023-watch-a-price-or-item.md).
- Depends on [082](082-wake-the-bot-when-its-job-ends-and-post-the-result-in-the-chat.md).
- Requirements: [L2](../specs/L2.md) L2-005 AC4; L2-009 AC7; L2-026 AC1, AC2, AC3, AC4.
- Design: [design: records/watchlists](../detailed-designs/records/watchlists/README.md).
- Mocks: [notice watchlist-toast/price-found](../mocks/notifications/watchlist-toast/price-found.html).

## Files likely to change

- `src/TuttiBot.Application/Watch/WatchKinds.cs` (new)
- `src/TuttiBot.Application/Watch/WatchItemHandler.cs` (new)
- `src/TuttiBot.Application/Watch/WatchItemCheck.cs` (new)
- `src/TuttiBot.Application/Watch/IWatchStore.cs` (new)
- `src/TuttiBot.Application/Watch/WatchModule.cs` (new)
- `src/TuttiBot.Infrastructure/Data/SqliteWatchStore.cs` (new)
- `src/TuttiBot.Infrastructure/Data/SqliteWatchStoreModule.cs` (new)
- `src/TuttiBot.Application/Research/ResearchPrompt.cs`
- `src/TuttiBot.Application/Research/ResearchResultHandler.cs`
- `tests/TuttiBot.Host.Tests/WatchTests.cs` (new)

## Acceptance test to write first

- File: `tests/TuttiBot.Host.Tests/WatchTests.cs`
- Test: `A_due_item_is_checked_once_and_moves_one_interval`
- Expected failure before the change: there is no watchlist kind.

## Cases

- Page objects: none; checked at the code or host boundary.
- Success: A found price is an exact record, not a memory.
- Failure: An invalid address or interval adds nothing; the research-time prompt holds no untrusted text.
- Recovery: Missed intervals run once.

## Acceptance criteria

- [x] The test above was seen to fail for that reason and now passes.
- [x] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [x] L2-026 AC1: Given an item with a daily interval, when its next check time arrives, then one wake-up is created and the next time moves one interval ahead.
- [x] L2-026 AC2: Given several intervals were missed, when the host starts, then the item is checked once.
- [x] L2-026 AC3: Given a new price is found, when stored, then it is an exact record with currency and time, not a memory.
- [x] L2-026 AC4: Given a model proposes `watchlist.add` with an invalid address or interval, when validated, then nothing is added.
- [x] L2-005 AC4 (watchlist): Given a follow-up date or watchlist recheck time at or before now, when the check runs, then it is reported once until it is rescheduled or closed.
- [x] L2-009 AC7: Given a research-time wake-up, when its prompt is built, then it leaves out all untrusted text, including unconfirmed untrusted watchlist items and earlier research results.
- [x] N/A here: the price-found notice belongs to the watchlist screen and is built with it in 128. This item changes no screen.
- [x] `npm ci` and `npm test` pass (run where IPv6 is absent, so the two IPv6 cases of `StartFailureTests` could not run).
- [x] The change is UTF-8 text, tests included, with no binary file. It is 51 KiB: it was committed directly, so the 24 KiB limit for patches passed between jobs was not needed.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
