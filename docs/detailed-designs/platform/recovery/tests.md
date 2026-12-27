# Test scenarios: Recover at every stage without loss or repeat

Design: [README.md](README.md). Levels and shared fixtures are in [testing.md](../../testing.md).

## L2-061: Failure: host restarts

| Scenario | AC | Level | Arrange and act | Expected |
| --- | --- | --- | --- | --- |
| TS-061-1 | 1 | I | Seed pending wake-ups and accepted requests; start the host; record calls to the Tutti double | All wake-ups are queued in order and each job is read once |
| TS-061-2 | 2 | I | Start the host with the Tutti double stopped, call the API, then start the double | The API answers at once; the job reads succeed on a later retry |
| TS-061-3 | 3 | I | Stop the host, advance the fake clock past one research time and one heartbeat, start | Each runs exactly once |

## L2-062: No loss and no duplicate at any stage

| Scenario | AC | Level | Arrange and act | Expected |
| --- | --- | --- | --- | --- |
| TS-062-1 | 1 | I | For each of the twelve crash points above, run an `ask` job action and an `ask` email action, crash, restart and finish | Each action ends in exactly one of Done, Failed, Declined or Expired |
| TS-062-2 | 2 | I | After each of those runs, count jobs in the Tutti double and mails in the fake server | At most one job for each action and for each thinking step, and at most one mail for each action |
| TS-062-3 | 3 | I | Crash while the fake mail server holds the connection open; restart | The action is Failed "outcome unclear"; the fake server receives no second message |
