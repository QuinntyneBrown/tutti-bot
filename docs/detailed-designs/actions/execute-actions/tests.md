# Test scenarios: Carry out actions and never repeat an unclear one

Design: [README.md](README.md). Levels and shared fixtures are in [testing.md](../../testing.md).

## L2-038: Unclear outcomes are not repeated

| Scenario | AC | Level | Arrange and act | Expected |
| --- | --- | --- | --- | --- |
| TS-038-1 | 1 | I | The fake mail server stalls after receiving the data | Failed "outcome unclear"; one connection only |
| TS-038-2 | 2 | I | Crash with an open attempt; restart | Marked the same; no send |
| TS-038-3 | 3 | I | Choose Try again with the bot's override set to run | A new action and a new request; nothing sent until approved |
| TS-038-4 | 4 | E | Run the shared viewport check of [testing.md](../../testing.md#viewport-check) on Approvals and Action Log with an unclear outcome | No sideways scroll at 360, 576, 768, 992 and 1200 px; the unclear mark and Try again are visible, unclipped and operable |

## L2-039: The host performs outside actions

| Scenario | AC | Level | Arrange and act | Expected |
| --- | --- | --- | --- | --- |
| TS-039-1 | 1 | I | Capture every draft of a full run with synthetic credentials set | No credential in any prompt or draft |
| TS-039-2 | 2 | I | Approve `email.send` | One message at the fake server from the host; no job for it |
| TS-039-3 | 3 | I | Approve `money.spend` and `account.signup` | Failed with the reason; no outside call |
| TS-039-4 | 4 | I | Run `photos.edit` with a fake agent that writes to `out` and also alters an original | The job got copies; the change is reported and the new files listed |
