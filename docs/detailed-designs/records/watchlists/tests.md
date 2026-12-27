# Test scenarios: Watch items and recheck them when due

Design: [README.md](README.md). Levels and shared fixtures are in [testing.md](../../testing.md).

## L2-026: Watchlists

| Scenario | AC | Level | Arrange and act | Expected |
| --- | --- | --- | --- | --- |
| TS-026-1 | 1 | I | A daily item reaches its time | One wake-up; next time one interval ahead |
| TS-026-2 | 2 | I | Stop for five intervals; start | Checked once |
| TS-026-3 | 3 | I | Return a new price from research | A reading with currency and time; no memory |
| TS-026-4 | 4 | U | Propose an item with `file:` address and an interval of "sometimes" | Nothing is added |
| TS-026-5 | 5 | E | Show a price read from a page | Source and time are shown |
| TS-026-6 | 6 | E | Run the shared viewport check of [testing.md](../../testing.md#viewport-check) on Watchlist, with add dialog and history | No sideways scroll at 360, 576, 768, 992 and 1200 px; items, fields, history and buttons are visible, unclipped and operable |
