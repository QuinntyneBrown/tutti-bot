# Test scenarios: Keep shared contacts, entities and life events

Design: [README.md](README.md). Levels and shared fixtures are in [testing.md](../../testing.md).

## L2-023: Contacts, entities and life events

| Scenario | AC | Level | Arrange and act | Expected |
| --- | --- | --- | --- | --- |
| TS-023-1 | 1 | I | Bot A writes a contact; bot B reads it | The same record |
| TS-023-2 | 2 | E | Save a life event with two contacts | It has date and title and is listed on each contact |
| TS-023-3 | 3 | E | Open a record a bot wrote | Bot, time and source are shown |
| TS-023-4 | 4 | I | Let a follow-up fall due | The named bots are woken |
| TS-023-5 | 5 | E | Save a follow-up without choosing a bot, then with none selected | The default bot is named; none is refused |
| TS-023-6 | 6 | I | Write from a tainted wake-up, then confirm | Marked untrusted until confirmed |
| TS-023-7 | 7 | E | Run the shared viewport check of [testing.md](../../testing.md#viewport-check) on Records, with drawer and dialogs | No sideways scroll at 360, 576, 768, 992 and 1200 px; tabs, rows, fields and buttons are visible, unclipped and operable |

## L2-024: Read shared data through defined queries

| Scenario | AC | Level | Arrange and act | Expected |
| --- | --- | --- | --- | --- |
| TS-024-1 | 1 | I | Script SQL and an unknown query name | Nothing is executed |
| TS-024-2 | 2 | I | Pass quotes and SQL fragments as arguments | Treated as values; the tables are intact |
| TS-024-3 | 3 | I | Seed 80 matches | 50 rows and `remaining` 30 |
| TS-024-4 | 4 | I | Script `records.delete` under ask | The record stays until approval |
| TS-024-5 | 5 | I | Script `records.query` with `more` | The next prompt holds the results |
