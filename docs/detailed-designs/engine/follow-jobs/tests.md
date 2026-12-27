# Test scenarios: Follow jobs, accept callbacks and report engine failures

Design: [README.md](README.md). Levels and shared fixtures are in [testing.md](../../testing.md).

## L2-030: Follow jobs

| Scenario | AC | Level | Arrange and act | Expected |
| --- | --- | --- | --- | --- |
| TS-030-1 | 1 | I | The double moves a job to Running then Succeeded; time the saved state and the UI event | Both change within 2 s of each step |
| TS-030-2 | 2 | I | Drop the stream between two events and let it reconnect | `Last-Event-ID` is sent; each status is applied once, none missed |
| TS-030-3 | 3 | I | Create 25 unfinished jobs and change one that has no stream | At most 20 streams are open; the other 5 are read at least every 30 s, and the change is saved within 2 s |
| TS-030-4 | 4 | I | End a job while the host is stopped; start | Status and result are read and handled once |
| TS-030-5 | 5 | E | On Jobs, cancel a running job and confirm | The cancel route is called; the row reads Cancelled only after the double reports it |
| TS-030-6 | 6 | I | The double sends `reset` and replays history after a job ended | No second wake-up or post; no state moves backwards |
| TS-030-7 | 7 | E | Run the shared viewport check of [testing.md](../../testing.md#viewport-check) on Jobs, with its drawer and cancel dialog | No sideways scroll at 360, 576, 768, 992 and 1200 px; every state column, the drawer and the buttons are visible, unclipped and operable |

## L2-031: Signed callbacks

| Scenario | AC | Level | Arrange and act | Expected |
| --- | --- | --- | --- | --- |
| TS-031-1 | 1 | I | Post a correctly signed callback; time it | Saved and answered 2xx within 10 s |
| TS-031-2 | 2 | I | Post with a wrong secret, a changed body and a time 6 minutes old | 401 each time; no row changes |
| TS-031-3 | 3 | I | Post the same `Tutti-Delivery` twice | Both answered 2xx; one wake-up exists |
| TS-031-4 | 4 | I | Post a validly signed callback whose job ID matches no request | Nothing is created |

## L2-032: Native workflows and schedules

| Scenario | AC | Level | Arrange and act | Expected |
| --- | --- | --- | --- | --- |
| TS-032-1 | 1 | I | Run the linked-action and schedule behaviour tests against the double with the permission, with both schedulers | The recorded bot outcomes are equal |
| TS-032-2 | 2 | I | Run without the permission | `LinkingWorkScheduler` is used; no workflow or schedule route is called |
| TS-032-3 | 3 | I | Put a foreign workflow and schedule in the double and run the native scheduler through cancel and cleanup | The foreign ones are never read for control or changed |

## L2-059: Failure: agent CLI signed out or at its limit

| Scenario | AC | Level | Arrange and act | Expected |
| --- | --- | --- | --- | --- |
| TS-059-1 | 1 | E | The double holds a job `agent-limit` with a message and reset time | The banner and Health show the message character for character |
| TS-059-2 | 2 | I | While paused, advance past a heartbeat and a research time, then send a chat message | No proactive job is sent; the message is saved and the chat shows the reason |
| TS-059-3 | 3 | I | Advance past `until`; separately, move a queued job to Running | Each resumes held work once |
| TS-059-4 | 4 | I | Fail 3 custom-profile jobs in a row with a summary and no reason | After the third, proactive work pauses and the summary is shown |
| TS-059-5 | 5 | E | Run the shared viewport check of [testing.md](../../testing.md#viewport-check) on Bots, Chat and Health with the signed-out and limit banners | No sideways scroll at 360, 576, 768, 992 and 1200 px; the banner text and reset time are visible, unclipped and operable |

## L2-060: Failure: invalid JSON from the model

| Scenario | AC | Level | Arrange and act | Expected |
| --- | --- | --- | --- | --- |
| TS-060-1 | 1 | I | Fail a think job with "The output does not match the schema" | Exactly one new request with a new key |
| TS-060-2 | 2 | I | Fail the retry too | A notice says what failed; no action row exists |
| TS-060-3 | 3 | I | Crash after the retry is saved; restart | No third request |
| TS-060-4 | 4 | I | Return invalid JSON twice for extraction, comparison and minutes in turn | Messages or transcript stay unprocessed and each failure is reported |
