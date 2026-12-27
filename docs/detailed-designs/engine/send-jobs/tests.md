# Test scenarios: Create each Tutti job once

Design: [README.md](README.md). Levels and shared fixtures are in [testing.md](../../testing.md).

## L2-027: Sign in to Tutti with its own token

| Scenario | AC | Level | Arrange and act | Expected |
| --- | --- | --- | --- | --- |
| TS-027-1 | 1 | E | On Setup, enter the Tutti double address and token | `GET /api/client` is called once and the screen shows the client name |
| TS-027-2 | 2 | I | The double answers 401 to a create, with further work queued | Sending pauses, one notice asks for a new token and no further call follows |
| TS-027-3 | 3 | I | Point the client at an HTTPS stub with an untrusted certificate | The call fails with a certificate reason; an architecture test finds no validation override |
| TS-027-4 | 4 | I | The double answers 429 with `Retry-After: 30`; advance the fake clock | No call before 30 s; one call after |
| TS-027-5 | 5 | I | Run the whole integration suite and collect the double's request log | Every method and path is a route of the client API |
| TS-027-6 | 6 | E | Run the shared viewport check of [testing.md](../../testing.md#viewport-check) on Setup and Settings | No sideways scroll at 360, 576, 768, 992 and 1200 px; address and token fields, the client name and the action buttons are visible, unclipped and operable |

## L2-028: Create jobs

| Scenario | AC | Level | Arrange and act | Expected |
| --- | --- | --- | --- | --- |
| TS-028-1 | 1 | I | Raise a thinking step, an extraction, a minutes and a research job; inspect rows before the double receives them | Each row exists first with ID and body; each call has a key from it and a limit in range |
| TS-028-2 | 2 | I | Return output that fails the schema from a double that does not check it | The draft holds `output.schema` and the host rejects the result |
| TS-028-3 | 3 | I | Build jobs with personal fields | `localOnly` is true; a draft built with no choice is true |
| TS-028-4 | 4 | I | Plan two ordered jobs | The second names the first in `dependsOn` |
| TS-028-5 | 5 | I | Plan a job that needs the first one's result; hold the first as Running | The second is not sent until success, and its prompt holds the output as data |
| TS-028-6 | 6 | U | Build a 130 KiB body and an over-budget prompt | Each is trimmed, or Refused with a notice to the owner, and not sent |
| TS-028-7 | 7 | I | Send any local job and read the draft | `callback.url` is loopback and `callback.secret` is 64 hexadecimal characters |
| TS-028-8 | 8 | U | Build a job that depends on a local job and asks for `localOnly` false | The draft is local |

## L2-029: Create each job once

| Scenario | AC | Level | Arrange and act | Expected |
| --- | --- | --- | --- | --- |
| TS-029-1 | 1 | I | The double creates the job and drops the reply; run the sender again | Same key and body; one job ID is recorded and the double holds one job |
| TS-029-2 | 2 | I | Drop the reply, advance 25 h, expire the key in the double, run | The host searches by request ID and adopts the job; no create call |
| TS-029-3 | 3 | I | As above with the list route answering 503 | No create call is made |
| TS-029-4 | 4 | I | Advance 8 days with no match in the double | No create call; a question waits on the Jobs screen |

## L2-058: Failure: Tutti is stopped

| Scenario | AC | Level | Arrange and act | Expected |
| --- | --- | --- | --- | --- |
| TS-058-1 | 1 | I | Stop the double, raise two actions | Both stay unsent; exactly one outage notice exists |
| TS-058-2 | 2 | I | Advance the fake clock and record send times | Gaps of 5, 10, 20 s and so on, capped at 300 s, each with the same key and body |
| TS-058-3 | 3 | I | Restart the double and advance to the next try | Each action's job is created once |
| TS-058-4 | 4 | E | Run the shared viewport check of [testing.md](../../testing.md#viewport-check) on Jobs, Bots and Chat with the Tutti-stopped banner | No sideways scroll at 360, 576, 768, 992 and 1200 px; the banner, its next-retry text and the unsent jobs are visible, unclipped and operable |
