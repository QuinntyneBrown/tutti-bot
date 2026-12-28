# 128 See watched items and their prices

**Status:** Completed

**Type:** Slice

**Journey:** Watch a price or item

**Effort:** 1

## Goal

The owner sees watched items with each price's source and time.

## Links

- Parent epic [023 — Watch a price or item](023-watch-a-price-or-item.md).
- Depends on [127](127-watch-a-price-and-record-each-reading.md).
- Requirements: [L2](../specs/L2.md) L2-026 AC5, AC6.
- Design: [design: records/watchlists](../detailed-designs/records/watchlists/README.md), [design system: table](../design-system/components/table.html), [design system: drawer](../design-system/components/drawer.html).
- Mocks: [watchlist/default](../mocks/pages/watchlist/default.html), [watchlist/loading](../mocks/pages/watchlist/loading.html), [watchlist/empty](../mocks/pages/watchlist/empty.html), [watchlist/error](../mocks/pages/watchlist/error.html), [watchlist/offline](../mocks/pages/watchlist/offline.html), [watchlist/focus](../mocks/pages/watchlist/focus.html), [dialog watch-item/default](../mocks/dialogs/watch-item/default.html), [dialog watch-item/untrusted](../mocks/dialogs/watch-item/untrusted.html).
- Mock moved here from 127: [notice watchlist-toast/price-found](../mocks/notifications/watchlist-toast/price-found.html).

## Files likely to change

- `src/TuttiBot.Host/Features/Watchlist/WatchlistEndpoints.cs` (new)
- `src/tutti-bot-web/projects/app/src/app/features/watchlist/watchlist-page/watchlist-page.ts`
- `src/tutti-bot-web/projects/app/src/app/features/watchlist/watchlist-page/watchlist-page.html`
- `src/tutti-bot-web/projects/app/src/app/features/watchlist/watchlist-page/watchlist-page.scss`
- `src/tutti-bot-web/projects/app/src/app/features/watchlist/watch-item-drawer/watch-item-drawer.ts` (new)
- `src/tutti-bot-web/projects/app/src/app/features/watchlist/watch-item-drawer/watch-item-drawer.html` (new)
- `src/tutti-bot-web/projects/app/src/app/features/watchlist/watch-item-drawer/watch-item-drawer.scss` (new)
- `src/tutti-bot-web/projects/app/src/app/features/watchlist/watchlist-api.ts` (new)
- `src/tutti-bot-web/projects/app/src/app/features/watchlist/watchlist.routes.ts`
- `tests/e2e/pages/watchlist-page.ts` (new)
- `tests/e2e/journeys/watchlist.spec.ts` (new)

## Acceptance test to write first

- File: `tests/e2e/journeys/watchlist.spec.ts`
- Test: `a watched item shows its price with source and time at every width`
- Expected failure before the change: the screen says "Not built yet".

## Cases

- Page objects: `watchlist-page.ts`.
- Success: `WatchlistPage.open()` shows readings.
- Failure: A failed load offers Try again.
- Recovery: Try again loads once.

## Acceptance criteria

- [x] The test above was seen to fail for that reason and now passes.
- [x] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [x] L2-026 AC5: Given a price was read from a web page, when shown, then its source and time are shown.
- [x] L2-026 AC6: The screens this item changes are usable at 360, 576, 768, 992 and 1200 px, with no sideways scroll or clipped control.
- [x] The screen matches the named mock states and passes the accessibility check in both themes.
- [x] `npm ci` and `npm test` pass (run where IPv6 is absent, so the two IPv6 cases of `StartFailureTests` could not run).
- [x] The change is UTF-8 text, tests included, with no binary file. It is 37 KiB: it was committed directly, so the 24 KiB limit for patches passed between jobs was not needed.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
