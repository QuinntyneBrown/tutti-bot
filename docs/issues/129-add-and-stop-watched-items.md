# 129 Add and stop watched items

**Status:** Completed

**Type:** Slice

**Journey:** Watch a price or item

**Effort:** 1

## Goal

The owner adds an item with interval and target price, and stops watching one.

## Links

- Parent epic [023 — Watch a price or item](023-watch-a-price-or-item.md).
- Depends on [128](128-see-watched-items-and-their-prices.md).
- Requirements: [L2](../specs/L2.md) L2-026 AC4, AC6.
- Design: [design: records/watchlists](../detailed-designs/records/watchlists/README.md), [ADR 0023](../adr/0023-choices-the-delivery-plan-makes.md).
- Mocks: [dialog add-watch/default](../mocks/dialogs/add-watch/default.html), [dialog add-watch/invalid](../mocks/dialogs/add-watch/invalid.html), [dialog add-watch/busy](../mocks/dialogs/add-watch/busy.html), [dialog add-watch/failed](../mocks/dialogs/add-watch/failed.html), [dialog stop-watching/default](../mocks/dialogs/stop-watching/default.html), [dialog stop-watching/busy](../mocks/dialogs/stop-watching/busy.html), [dialog stop-watching/failed](../mocks/dialogs/stop-watching/failed.html), [notice watchlist-toast/success](../mocks/notifications/watchlist-toast/success.html), [notice watchlist-toast/info](../mocks/notifications/watchlist-toast/info.html).

## Files likely to change

- `src/TuttiBot.Host/Features/Watchlist/WatchlistEndpoints.cs`
- `src/tutti-bot-web/projects/app/src/app/features/watchlist/watchlist-page/watchlist-page.ts`
- `src/tutti-bot-web/projects/app/src/app/features/watchlist/watchlist-page/watchlist-page.html`
- `src/tutti-bot-web/projects/app/src/app/features/watchlist/watchlist-page/watchlist-page.scss`
- `src/tutti-bot-web/projects/app/src/app/features/watchlist/add-watch-dialog/add-watch-dialog.ts` (new)
- `src/tutti-bot-web/projects/app/src/app/features/watchlist/add-watch-dialog/add-watch-dialog.html` (new)
- `src/tutti-bot-web/projects/app/src/app/features/watchlist/add-watch-dialog/add-watch-dialog.scss` (new)
- `src/tutti-bot-web/projects/app/src/app/features/watchlist/stop-watching-dialog/stop-watching-dialog.ts` (new)
- `src/tutti-bot-web/projects/app/src/app/features/watchlist/stop-watching-dialog/stop-watching-dialog.html` (new)
- `src/tutti-bot-web/projects/app/src/app/features/watchlist/stop-watching-dialog/stop-watching-dialog.scss` (new)
- `src/tutti-bot-web/projects/app/src/app/features/watchlist/watchlist-api.ts`
- `tests/e2e/pages/watchlist-page.ts`
- `tests/TuttiBot.Host.Tests/WatchApiTests.cs` (new)
- `tests/e2e/journeys/watch-add.spec.ts` (new)

## Acceptance test to write first

- File: `tests/TuttiBot.Host.Tests/WatchApiTests.cs`
- Test: `An_invalid_address_adds_nothing`
- Expected failure before the change: there is no route.

## Cases

- Page objects: `watchlist-page.ts`.
- Success: `WatchlistPage.add()` and `stop()` work.
- Failure: An invalid address or interval is refused with its reason.
- Recovery: A failed add keeps the values.

## Acceptance criteria

- [x] The test above was seen to fail for that reason and now passes.
- [x] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [x] L2-026 AC4: Given a model proposes `watchlist.add` with an invalid address or interval, when validated, then nothing is added.
- [x] L2-026 AC6: The screens this item changes are usable at 360, 576, 768, 992 and 1200 px, with no sideways scroll or clipped control.
- [x] The screen matches the named mock states and passes the accessibility check in both themes.
- [x] `npm ci` and `npm test` pass (run where IPv6 is absent, so the two IPv6 cases of `StartFailureTests` could not run).
- [x] The change is UTF-8 text, tests included, with no binary file. It is 38 KiB: it was committed directly, so the 24 KiB limit for patches passed between jobs was not needed.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
