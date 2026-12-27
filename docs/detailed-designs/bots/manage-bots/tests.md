# Test scenarios: Manage bots, their instructions and goals

Design: [README.md](README.md). Levels and shared fixtures are in [testing.md](../../testing.md).

## L2-001: Create and manage bots

| Scenario | AC | Level | Arrange and act | Expected |
| --- | --- | --- | --- | --- |
| TS-001-1 | 1 | E | Create a bot with a 1-character and then a 60-character name and a 2,000-character purpose | Each is listed with the default policy and limits |
| TS-001-2 | 2 | E | Save an empty name, a 61-character name, a used name in another case and a 2,001-character purpose | Nothing is saved; the field states the fix |
| TS-001-3 | 3 | I | Pause a bot, fire a timer, a folder event and a research time twice, then resume | No wake-up while paused; afterwards one for each kind |
| TS-001-4 | 4 | I | Delete a bot with memories, a running job, an open approval, a contact and log entries | Private rows gone, job cancelled, approval declined, contact and redacted log rows remain; a job whose create reply was lost is found and cancelled |
| TS-001-5 | 5 | E | Run the shared viewport check of [testing.md](../../testing.md#viewport-check) on Bots, with the create and delete dialogs | No sideways scroll at 360, 576, 768, 992 and 1200 px; bot rows, name and purpose fields and dialog buttons are visible, unclipped and operable |

## L2-002: Agents file and purpose

| Scenario | AC | Level | Arrange and act | Expected |
| --- | --- | --- | --- | --- |
| TS-002-1 | 1 | I | Save an 8,000-character agents file, then wake the bot and capture the prompt | The prompt holds the new text; 8,001 characters are refused |
| TS-002-2 | 2 | I | Script a model answer and a research result that ask to rewrite the purpose and agents file | Both stay unchanged; the unknown action is rejected |
| TS-002-3 | 3 | I | Give two bots marker strings in both fields and capture each prompt | Neither prompt holds the other bot's marker |
| TS-002-4 | 4 | E | Run the shared viewport check of [testing.md](../../testing.md#viewport-check) on Bot Profile | No sideways scroll at 360, 576, 768, 992 and 1200 px; purpose and agents file fields, their counters and Save are visible, unclipped and operable |

## L2-003: Goals

| Scenario | AC | Level | Arrange and act | Expected |
| --- | --- | --- | --- | --- |
| TS-003-1 | 1 | I | Add and edit a goal, reading with a counting fake vector index | Stored text is exact and the index is not called |
| TS-003-2 | 2 | I | Hold active, paused and done goals; capture the prompt | Every active goal is present and no other |
| TS-003-3 | 3 | I | Script `goal.change` with policy ask and end the wake-up | The goal is unchanged; a request waits; approval applies it |
| TS-003-4 | 4 | I | Script `goal.progress` | A dated note is added; title, description and status are unchanged |
| TS-003-5 | 5 | E | Save a 101-character title, a 501-character description and an eleventh active goal | Each is refused with the limit stated |
| TS-003-6 | 6 | E | Run the shared viewport check of [testing.md](../../testing.md#viewport-check) on Goals, with the goal dialog | No sideways scroll at 360, 576, 768, 992 and 1200 px; goal rows, notes and dialog fields are visible, unclipped and operable |
