# Test scenarios: Hold meetings between bots and keep minutes

Design: [README.md](README.md). Levels and shared fixtures are in [testing.md](../../testing.md).

## L2-025: Meetings and minutes

| Scenario | AC | Level | Arrange and act | Expected |
| --- | --- | --- | --- | --- |
| TS-025-1 | 1 | E | Start with two bots and send a message; capture prompts | One answer at a time; each prompt holds only that bot's private data and the transcript |
| TS-025-2 | 2 | I | End the meeting | Exactly one minutes record with participants and date |
| TS-025-3 | 3 | I | Three participants; delete one bot's copy of a memory | Each had its own; the others remain |
| TS-025-4 | 4 | E | Put one bot at its limit | Skipped with a visible reason |
| TS-025-5 | 5 | I | Crash during processing; restart | Finishes with one minutes record and no duplicate memory |
| TS-025-6 | 6 | I | Use a transcript longer than the budget | Ordered parts, each within budget, none missing |
| TS-025-7 | 7 | I | Ask each bot to read minutes, a non-participant included | All minutes are available |
| TS-025-8 | 8 | E | Open the start dialog | It warns that memories can reach other bots through what is said |
| TS-025-9 | 9 | E | Run the shared viewport check of [testing.md](../../testing.md#viewport-check) on Meetings, live and minutes | No sideways scroll at 360, 576, 768, 992 and 1200 px; the transcript, start and end controls and minutes are visible, unclipped and operable |
