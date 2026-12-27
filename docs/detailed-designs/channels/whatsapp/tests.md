# Test scenarios: Pass WhatsApp messages through the sidecar and accept codes

Design: [README.md](README.md). Levels and shared fixtures are in [testing.md](../../testing.md).

## L2-046: WhatsApp sidecar

| Scenario | AC | Level | Arrange and act | Expected |
| --- | --- | --- | --- | --- |
| TS-046-1 | 1 | E | Pair on Channels with the fake sidecar | The code is shown, then Connected |
| TS-046-2 | 2 | I | Send an inbound message with odd spacing and emoji through the fake socket | The host receives it unchanged, with the secret, over loopback |
| TS-046-3 | 3 | I | Call both endpoints without the secret, with a wrong one and from a non-loopback peer address | Refused |
| TS-046-4 | 4 | A | Inspect the sidecar sources and dependencies | No approval, routing or policy code; no database |
| TS-046-5 | 5 | I | Kill the sidecar repeatedly | Restarts after 1, 2, 4 s and so on, capped at 300 s |
| TS-046-6 | 6 | I | Stop the host, then kill it in a second run | No sidecar process remains in either case |
| TS-046-7 | 7 | E | Run the shared viewport check of [testing.md](../../testing.md#viewport-check) on Channels, pairing states | No sideways scroll at 360, 576, 768, 992 and 1200 px; the code, state and buttons are visible, unclipped and operable |

## L2-047: WhatsApp chat and approvals

| Scenario | AC | Level | Arrange and act | Expected |
| --- | --- | --- | --- | --- |
| TS-047-1 | 1 | I | Send `Ledger: hello` and `hello` | Ledger gets the first; the default bot the second |
| TS-047-2 | 2 | I | Send from another number and a group | Dropped and counted; no text stored |
| TS-047-3 | 3 | I | Send `YES <code>` and, for another, `NO <code>`, each twice | Approved once; declined once |
| TS-047-4 | 4 | I | Send unknown, used and expired codes | Nothing runs; the reply says so |
| TS-047-5 | 5 | I | Send 5 wrong codes in 10 minutes, then a right one | Paused for 10 minutes; the UI says so |
| TS-047-6 | 6 | I | Raise a request with a 5,000-character body | The message asks for a UI decision and holds no code |
