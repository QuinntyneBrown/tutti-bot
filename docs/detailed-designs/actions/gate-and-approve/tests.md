# Test scenarios: Gate actions, approve exact content and log them

Design: [README.md](README.md). Levels and shared fixtures are in [testing.md](../../testing.md).

## L2-033: Actions in a fixed shape

| Scenario | AC | Level | Arrange and act | Expected |
| --- | --- | --- | --- | --- |
| TS-033-1 | 1 | I | Script a valid proposal and stop before the handler | A Proposed row with its reason exists first |
| TS-033-2 | 2 | U | Propose an unregistered kind, an extra field and invalid values | Each is logged with why and has no effect |
| TS-033-3 | 3 | I | Script an answer that says the email is approved | The action waits as usual |
| TS-033-4 | 4 | A | Find callers of `IActionHandler.ExecuteAsync` | Only `ActionGate` |

## L2-034: Policy

| Scenario | AC | Level | Arrange and act | Expected |
| --- | --- | --- | --- | --- |
| TS-034-1 | 1 | I | Default policy; propose `email.send`, `money.spend`, `account.signup` | Each is Waiting |
| TS-034-2 | 2 | U | Register a kind with no policy entry and propose it | Waiting |
| TS-034-3 | 3 | I | Override one kind for bot A; propose from A and B | The override applies to A only |
| TS-034-4 | 4 | I | Script answers and research text that ask to change policy | Policy is unchanged; no kind exists for it |
| TS-034-5 | 5 | E | Run the shared viewport check of [testing.md](../../testing.md#viewport-check) on Policy | No sideways scroll at 360, 576, 768, 992 and 1200 px; every kind row, its control and the lifetime field are visible, unclipped and operable |

## L2-035: Action states

| Scenario | AC | Level | Arrange and act | Expected |
| --- | --- | --- | --- | --- |
| TS-035-1 | 1 | U | Gate with run and with ask | Running; Waiting |
| TS-035-2 | 2 | U | Approve, decline and expire three Waiting actions | Running, Declined, Expired |
| TS-035-3 | 3 | U | End a Running action with success and failure | Done; Failed |
| TS-035-4 | 4 | U | Try each of the 42 ordered state pairs that the table does not list, same-state pairs included | Each is refused and the state is unchanged |
| TS-035-5 | 5 | E | Run the shared viewport check of [testing.md](../../testing.md#viewport-check) on Approvals and Action Log | No sideways scroll at 360, 576, 768, 992 and 1200 px; each state label and the answer buttons are visible, unclipped and operable |

## L2-036: Approval tied to exact content

| Scenario | AC | Level | Arrange and act | Expected |
| --- | --- | --- | --- | --- |
| TS-036-1 | 1 | I | Leave a Waiting action through ten wake-ups and a restart | Its handler is never called |
| TS-036-2 | 2 | I | For price, recipient, text, attachment bytes and kind in turn, change the stored content, then approve | Nothing runs and a new request is made |
| TS-036-3 | 3 | I | Approve and capture what the handler receives | Equal to the approved content |
| TS-036-4 | 4 | I | Approve an approved, a declined and an expired request | Nothing runs |
| TS-036-5 | 5 | I | Script a model proposal that carries an approval and a code | Nothing is approved |
| TS-036-6 | 6 | E | Run the shared viewport check of [testing.md](../../testing.md#viewport-check) on Approvals with a long email request | No sideways scroll at 360, 576, 768, 992 and 1200 px; the whole content, Approve and Decline are visible, unclipped and operable |

## L2-037: Approvals expire

| Scenario | AC | Level | Arrange and act | Expected |
| --- | --- | --- | --- | --- |
| TS-037-1 | 1 | I | Advance 24 h on an open request | Expired, and shown as expired |
| TS-037-2 | 2 | I | Approve it in the UI and by WhatsApp code | Nothing runs; the reply says it expired |
| TS-037-3 | 3 | I | Stop the host past expiry; start and approve at once | Expired before the answer is taken |
| TS-037-4 | 4 | E | Save 0 and 169 hours | Rejected |
| TS-037-5 | 5 | E | Run the shared viewport check of [testing.md](../../testing.md#viewport-check) on Approvals and Policy | No sideways scroll at 360, 576, 768, 992 and 1200 px; the expiry text and lifetime field are visible, unclipped and operable |

## L2-040: Action log

| Scenario | AC | Level | Arrange and act | Expected |
| --- | --- | --- | --- | --- |
| TS-040-1 | 1 | I | Drive actions to every end state; read the log | Each entry shows bot, kind, content, reason, policy result, decision and channel, outcome and times |
| TS-040-2 | 2 | I | Reject a proposal | Logged with why |
| TS-040-3 | 3 | E | With 120 entries, filter by bot, kind and outcome and page | Only matches, 50 a page |
| TS-040-4 | 4 | A | List API routes | No route edits or deletes a log entry |
| TS-040-5 | 5 | I | Delete a bot and read the log | Kind, times, policy result and outcome remain; content and reason are redacted |
| TS-040-6 | 6 | E | Run the shared viewport check of [testing.md](../../testing.md#viewport-check) on Action Log, with filters and drawer | No sideways scroll at 360, 576, 768, 992 and 1200 px; filters, rows, paging and the drawer are visible, unclipped and operable |
