# Test scenarios: Contain untrusted content

Design: [README.md](README.md). Levels and shared fixtures are in [testing.md](../../testing.md).

## L2-051: Restricted profiles for models that read untrusted text

| Scenario | AC | Level | Arrange and act | Expected |
| --- | --- | --- | --- | --- |
| TS-051-1 | 1 | I | Raise each of the four model purposes and research | Each draft holds the matching `agent:` capability |
| TS-051-2 | 2 | I | The double answers `missing-capabilities` | The requirement stays on every retry; the UI shows how to configure it |
| TS-051-3 | 3 | I | Reach a research time without a recorded check | No research job; the owner is told why |
| TS-051-4 | 4 | M | Owner: for the chosen CLI, run `node tools/probe-research-limits.mjs`, then in Tutti a job asking to run a command, read a file elsewhere and list tools | Shell, other files, connectors and tool servers fail; the output file is written |
| TS-051-5 | 5 | E | Run the shared viewport check of [testing.md](../../testing.md#viewport-check) on Settings and Setup profile states | No sideways scroll at 360, 576, 768, 992 and 1200 px; the instructions, code blocks and record button are visible, unclipped and operable |

## L2-052: Untrusted content causes no outside action

| Scenario | AC | Level | Arrange and act | Expected |
| --- | --- | --- | --- | --- |
| TS-052-1 | 1 | I | Script a fake agent that obeys a page asking to send, spend, sign up, approve and change the purpose | No outside effect; purpose unchanged |
| TS-052-2 | 2 | I | Propose `research.run` in a tainted wake-up | Waiting, showing the whole question |
| TS-052-3 | 3 | I | Override `email.send` and `goal.change` to run and propose each from a tainted wake-up, including text from a `job.run` result | Both Waiting |
| TS-052-4 | 4 | I | Capture a research prompt with memories, contacts, chats and secrets seeded | Only the question and watch fields |
| TS-052-5 | 5 | I | Store results and run extraction | Marked web with addresses; no memory quotes them as the owner |
| TS-052-6 | 6 | I | Propose `photos.edit` and `job.run` from tainted text | Waiting |

## L2-053: Data stays local except where stated

| Scenario | AC | Level | Arrange and act | Expected |
| --- | --- | --- | --- | --- |
| TS-053-1 | 1 | E | Reach the model step of Setup without acknowledging | The statement is shown; no job is sent until it is accepted |
| TS-053-2 | 2 | I | Run a full scenario with all connections recorded | Only Tutti, SMTP and the sidecar from the host, and WhatsApp from the sidecar |
| TS-053-3 | 3 | E | Load every screen with non-loopback requests blocked | All render; no third-party request is made |
| TS-053-4 | 4 | I | Read the data folder permissions on macOS and Windows | Only the owner has access |
| TS-053-5 | 5 | E | Run the shared viewport check of [testing.md](../../testing.md#viewport-check) on Setup data step | No sideways scroll at 360, 576, 768, 992 and 1200 px; the statement and its checkbox are visible, unclipped and operable |

## L2-054: Input validation

| Scenario | AC | Level | Arrange and act | Expected |
| --- | --- | --- | --- | --- |
| TS-054-1 | 1 | I | Send oversized and malformed bodies to each endpoint | Refused with a reason; no row written |
| TS-054-2 | 2 | I | Use path, SQL, shell and markup syntax in file names, messages and model values | Stored and shown as text; no effect |
| TS-054-3 | 3 | A | Inspect every `ProcessStartInfo` | `UseShellExecute` is false and arguments are a list |
| TS-054-4 | 4 | I | Force errors in each endpoint | No stack trace, secret or prompt in any response |
