# Test scenarios: Run wake-ups one at a time, within limits

Design: [README.md](README.md). Levels and shared fixtures are in [testing.md](../../testing.md).

## L2-007: Durable wake queue, one at a time

| Scenario | AC | Level | Arrange and act | Expected |
| --- | --- | --- | --- | --- |
| TS-007-1 | 1 | I | Crash at the point between insert and channel write; restart | The wake-up is present and handled |
| TS-007-2 | 2 | I | Crash after an action is saved and before Done; restart | It is handled again; no second action or job |
| TS-007-3 | 3 | I | Block one bot's thinking job; raise two wake-ups for it and one for another bot | The second waits for the first; the other bot proceeds |
| TS-007-4 | 4 | I | Seed five unhandled rows with known order; start | Queued in saved order |

## L2-011: Steps per wake-up

| Scenario | AC | Level | Arrange and act | Expected |
| --- | --- | --- | --- | --- |
| TS-011-1 | 1 | I | Limit 8; script `more: true` forever | Eight think jobs, no ninth; the log records the limit |
| TS-011-2 | 2 | E | Enter 0 and 21 steps | Rejected with the range |
| TS-011-3 | 3 | I | Crash after step 3; restart with `more: true` | The next step is number 4 and at most 8 run in all |
| TS-011-4 | 4 | E | Run the shared viewport check of [testing.md](../../testing.md#viewport-check) on Limits | No sideways scroll at 360, 576, 768, 992 and 1200 px; every limit field, its message and Save are visible, unclipped and operable |

## L2-012: Daily call limit

| Scenario | AC | Level | Arrange and act | Expected |
| --- | --- | --- | --- | --- |
| TS-012-1 | 1 | I | Set the limit to the used count; raise two wake-ups | No job; both held; one notice that day |
| TS-012-2 | 2 | I | Advance past local midnight with the host running, and again with it stopped | The count is new and held wake-ups run in both cases |
| TS-012-3 | 3 | E | At the limit, ask "How's it going?" | The host answers from saved state with no job |
| TS-012-4 | 4 | I | One call left; reserve from two threads at once, 100 times | Exactly one succeeds each time |
| TS-012-5 | 5 | E | Run the shared viewport check of [testing.md](../../testing.md#viewport-check) on Limits and Chat at the limit | No sideways scroll at 360, 576, 768, 992 and 1200 px; the daily call field and the limit reason line are visible, unclipped and operable |
