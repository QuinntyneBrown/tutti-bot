# Deliver messages and notices, and send email

## Overview

A bot reaches the owner in the UI, on WhatsApp or by email. The UI always shows everything. Email is outbound
only ([ADR 0013](../../../adr/0013-channels-whatsapp-and-email.md)): notices to the owner and approved messages
to others.

**notice** — host message about a failure, a request or a limit, with a key so that it is sent once

**delivery** — record of one message or notice on one channel, with its state

The test scenarios for every acceptance criterion are in [tests.md](tests.md).

## Description

**Routing.** `ChannelRouter` writes a `Delivery` in the transaction that saves the message or notice. The UI
needs none. A reply goes to the channel of the message it answers. A notice goes to the UI and to the owner's
chosen channel: `ui`, `whatsapp` or `email`. Deliveries are `Pending`, `Sending`, `Sent`, `Failed` or
`Unclear`. `DeliveryService` sends `Pending` ones. A `Sending` row found at start becomes `Unclear` and is not
resent. A failed delivery leaves the message in the UI marked "not delivered". What a bot writes without being asked is a
notice too. Until the owner chooses, notices stay in the UI. Each message and each request has at most one delivery,
and `POST /api/bots/{id}/messages/{id}/deliver` sends a failed or unclear one once more. A condition that the banners
show, such as a stopped Tutti, is a notice of the whole host after it has held for a minute, once while it holds. Only
outside this app is it sent as a notice (these choices are proposed by an agent).

**WhatsApp down.** The sidecar status, 60 s without an answer to `GET /status`, or a send that the sidecar
refuses as not connected sets `Disconnected` with the time. While so, a due WhatsApp notice is sent by email once, without an approval code, and recorded as a
delivery on `email` under the notice key. With neither channel it stays `Failed` in the UI. Reconnection clears
the state. A key already delivered by email is not sent again. The host checks a linked sidecar every
ten seconds and limits probes to the time remaining before the minute expires. Only a definite failure
permits switching the claimed delivery to email. Neither an uncertain send nor a direct chat or decision
reply can be redirected. The Channels screen shows the disconnect time and any undelivered open requests.

**Email.** `SmtpMailSender` uses MailKit 5.2.0. It requires TLS, either implicit or `STARTTLS` that shall
succeed, with certificate validation that has no override. Settings hold server, port, user, sender and owner
address; the password goes only to the credential store. Port 465 starts with TLS and every other port shall
switch with `STARTTLS`. Mail comes from the user name if that is an address, else from the owner's address. A blank
password keeps the stored one, but only for the server and user it was given for (proposed by an agent). `MailValidator` rejects a line break in a recipient
or subject, more than one recipient in a field, and attachments outside the watched folders or over 16 MiB in
all. An `email.send` message is built from the approved content only. The product opens no mailbox: no IMAP or
POP client is referenced.

**UI.** Channels reads and updates the account at `/api/settings/email`. The optional `notices` field
selects ui, whatsapp or email. Omission keeps the previous choice. An owner without an account can
select ui or whatsapp with the mail fields empty. The password is cleared after a successful save.
Only a separate press of Send test email posts to `/api/settings/email/test` for the saved account.
The browser test host replaces the mail sender, including for account tests.

## Requirements

| L2 ID | Refines (L1) | Requirement |
|-------|--------------|-------------|
| `L2-045` | `L1-011` | ChannelRouter must deliver messages to the UI, WhatsApp or email and record each delivery. |
| `L2-048` | `L1-011` | The host must send notices to the owner and approved emails to others over SMTP with TLS. |
| `L2-063` | `L1-014` | The host must show the disconnection in the UI and use email. |

## Diagrams

### System context

Mail leaves through the owner's server; WhatsApp is reached through the sidecar.

![System context — Deliver messages and notices, and send email](diagrams/c4-context.png)

### Containers

The host decides the route; the sidecar only passes what it is given.

![Containers — Deliver messages and notices, and send email](diagrams/c4-container.png)

### Components

Each channel implements one interface.

![Components — Deliver messages and notices, and send email](diagrams/c4-component.png)

### Class structure

A delivery is claimed before it is sent.

![Class structure — Deliver messages and notices, and send email](diagrams/class-structure.png)

### Behaviour — deliver with fallback

A notice survives a restart as a pending row and is sent once.

![Behaviour — deliver with fallback — Deliver messages and notices, and send email](diagrams/sequence-route.png)

### Behaviour — save email settings

The password never reaches the database.

![Behaviour — save email settings — Deliver messages and notices, and send email](diagrams/sequence-settings.png)
