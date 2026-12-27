# Test scenarios: Deliver messages and notices, and send email

Design: [README.md](README.md). Levels and shared fixtures are in [testing.md](../../testing.md).

## L2-045: Route messages

| Scenario | AC | Level | Arrange and act | Expected |
| --- | --- | --- | --- | --- |
| TS-045-1 | 1 | I | Reply to a UI chat and to a WhatsApp message | The first shows in the chat; the second goes to WhatsApp and shows in the UI |
| TS-045-2 | 2 | I | Raise a failure and a request with each channel choice | Shown in the UI and on the chosen channel |
| TS-045-3 | 3 | I | Make the sidecar refuse a send | Message stays, marked not delivered |
| TS-045-4 | 4 | I | Crash after save and before send; then crash after send and restart each | The pending one is delivered once; the sent one is not resent |
| TS-045-5 | 5 | E | Run the shared viewport check of [testing.md](../../testing.md#viewport-check) on Chat and Channels with a failed delivery | No sideways scroll at 360, 576, 768, 992 and 1200 px; the delivery mark and channel choice are visible, unclipped and operable |

## L2-048: Email

| Scenario | AC | Level | Arrange and act | Expected |
| --- | --- | --- | --- | --- |
| TS-048-1 | 1 | I | Save settings; search files, database and logs for the password | Only the credential store holds it |
| TS-048-2 | 2 | I | Approve a mail with an attachment | Recipient, subject, body and bytes equal the approved content |
| TS-048-3 | 3 | I | Point at a server without TLS and one with an untrusted certificate | Nothing is sent |
| TS-048-4 | 4 | U | Give a recipient and a subject with CR or LF | Rejected |
| TS-048-5 | 5 | A | Inspect package references and put mail in the fake server | No mail-reading client exists; nothing is read |
| TS-048-6 | 6 | E | Run the shared viewport check of [testing.md](../../testing.md#viewport-check) on Channels email form | No sideways scroll at 360, 576, 768, 992 and 1200 px; all fields, messages and Save are visible, unclipped and operable |

## L2-063: Failure: WhatsApp disconnects

| Scenario | AC | Level | Arrange and act | Expected |
| --- | --- | --- | --- | --- |
| TS-063-1 | 1 | I | The fake sidecar reports disconnected; separately it stops answering for 60 s | The UI shows it with the time |
| TS-063-2 | 2 | I | While disconnected with email set, raise a request notice | One email, no code |
| TS-063-3 | 3 | I | With no channel working, raise a notice | In the UI marked undelivered |
| TS-063-4 | 4 | I | Reconnect | State clears; emailed notices are not resent |
| TS-063-5 | 5 | E | Run the shared viewport check of [testing.md](../../testing.md#viewport-check) on Channels and the WhatsApp banner | No sideways scroll at 360, 576, 768, 992 and 1200 px; the banner, time and pair control are visible, unclipped and operable |
