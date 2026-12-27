# Test scenarios: Build the prompt and take one thinking step

Design: [README.md](README.md). Levels and shared fixtures are in [testing.md](../../testing.md).

## L2-009: Context assembly

| Scenario | AC | Level | Arrange and act | Expected |
| --- | --- | --- | --- | --- |
| TS-009-1 | 1 | I | Seed two bots with marker strings in every private table; build one prompt | All parts for that bot are present and no marker of the other |
| TS-009-2 | 2 | U | Give each section far more text than the budget | At most 24,000 characters; older messages, state and low memories go first; the fixed sections remain |
| TS-009-3 | 3 | U | Include file text containing `<<end 1>>` and a forged data header | It is delimited, labelled and escaped |
| TS-009-4 | 4 | I | Seed synthetic secrets; inspect every prompt of a full run | No secret appears |
| TS-009-5 | 5 | I | Name a contact in a message and set a follow-up 14 and 15 days ahead | The contact and the 14-day item are added; the 15-day one is not |
| TS-009-6 | 6 | U | Include one untrusted memory, then one untrusted record, then neither | The wake-up is marked tainted in the first two cases only |
| TS-009-7 | 7 | I | Build a research-time prompt with untrusted watch items and earlier research | None of that text is present |

## L2-010: Thinking step and answer validation

| Scenario | AC | Level | Arrange and act | Expected |
| --- | --- | --- | --- | --- |
| TS-010-1 | 1 | I | Raise a wake-up and capture the draft | `custom`, `output.schema`, 300 s and `agent:tutti-bot-think` |
| TS-010-2 | 2 | U | Feed non-JSON, a schema violation, an unknown kind and a bad value | No action runs from any of them |
| TS-010-3 | 3 | I | Script one invalid answer then a valid one | One retry with a new key; the valid actions run |
| TS-010-4 | 4 | I | Script two invalid answers | The wake-up ends, the owner is told and no third job is sent |
