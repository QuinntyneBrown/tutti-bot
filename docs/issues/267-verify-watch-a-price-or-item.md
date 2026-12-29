# 267 Verify watch a price or item journey end to end

**Status:** Completed

**Type:** Slice

**Journey:** Watch a price or item

**Effort:** 0.25

## Goal

Audit and verify the `Watch a price or item` journey against its linked L2 acceptance criteria and automated Host and Playwright E2E test suites.

## Links

- [L2-026](../specs/L2.md#l2-026-watchlist)

## Acceptance criteria

- [x] L2-026 — Watched items record dated prices with sources, validate inputs, support removal, recover from load failures, and fit every viewport width (`WatchTests`, `WatchApiTests`, `watchlist.spec.ts`, `watch-add.spec.ts`).

## Definition of done

- [x] Check requirements and trace coverage.
- [x] Verify journey mapping.
- [x] Check affected Magic Patterns states — N/A: verification slice.
- [x] Check HTML mocks in both themes — N/A: verification slice.
- [x] Verify component and token reuse — N/A: verification slice.
- [x] Review detailed design.
- [x] Run targeted Host and Playwright E2E tests.
- [x] Update requirements, issue and epic.

## Notes

- Verified `WatchTests`, `WatchApiTests` (included in 71/71 Batch B Host run), `watchlist.spec.ts` (2/2), and `watch-add.spec.ts` (1/1).
- `L2-026` is `Implemented`.
