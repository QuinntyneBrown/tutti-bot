# Pass WhatsApp messages through the sidecar and accept codes

## Overview

A small Node process, the sidecar, holds the WhatsApp connection with Baileys, an unofficial client library
(MIT). It passes messages in and out and decides nothing. The host routes messages and judges approval codes.

**pairing** — linking the sidecar to the owner's WhatsApp account by scanning a code

**approval code** — 6 characters, single use, that names one open request in a `YES` or `NO` reply

The test scenarios for every acceptance criterion are in [tests.md](tests.md).

## Description

**Process.** `SidecarSupervisor` starts `sidecar.js` with the Node path saved in `install.json`, with no shell, and writes one JSON line to its
standard input: `{ "protocol": 1, "secret", "stateKey", "hostUrl", "stateDir" }`. `secret` is 32 random bytes
new for each start; `stateKey` comes from the credential store. The sidecar listens on a free loopback port and
prints `{ "ready": true, "port": n }`. It exits when standard input closes. The host restarts it after an exit
with delays from 1 s doubling to 5 min, reset after 10 minutes of running. On Windows the child also joins a
job object that ends with the host.

**Protocol.** Both directions use JSON over HTTP on `127.0.0.1` with `Authorization: Bearer <secret>`,
compared in constant time. A missing secret, another `Host` header or a peer that is not loopback is refused.
Bodies are limited to 256 KiB. The host answers `2xx` to a message it refuses for size and tells the owner,
so that the sidecar does not retry it for ever.

| Direction | Call | Body |
| --- | --- | --- |
| host to sidecar | `GET /status` | returns `{ state, since }` |
| host to sidecar | `POST /pair`, `POST /unpair` | none |
| host to sidecar | `POST /send` | `{ deliveryId, messageId, to, text }` |
| sidecar to host | `POST /sidecar/events` `message` | `{ id, from, chat, fromMe, group, text, at }` |
| sidecar to host | `status` | `{ state: pairing, connected, disconnected or loggedOut, at }` |
| sidecar to host | `qr` | `{ code, expiresAt }` |

**Pairing** — `POST /api/whatsapp/pair` needs a saved owner number. It ends a wait for the next start, unlinks what was
linked, and asks for a code; `POST /api/whatsapp/unpair` cancels. `GET /api/whatsapp` gives the number, state, code, how
pairing ended (`expired`, or `unreachable` when no code came) and the seconds to the next start. States and codes reach
the host in order. When WhatsApp stops offering codes, the sidecar stops too, until the owner asks again. That an account
is linked is kept as a setting (these choices are proposed by an agent).

The sidecar forwards inbound text unchanged and retries until the host answers `2xx`; the host drops a repeated
`id`. It remembers `deliveryId`s it has sent for the life of the process.

**Sign-in state.** Baileys' keys are written only through an AES-256-GCM file store under `stateKey`. Without
the key the files are unreadable.

**Inbound** — `WhatsAppInbound` in the host:

1. An `id` that the host itself sent (`sent_message_ids`) is dropped, so that a reply never returns as a message.
   The host chooses each `messageId` and commits it before `/send`, and the sidecar gives it to Baileys, so an
   echo cannot arrive before the ID is known.
2. A sender other than the owner number, or a group, is counted and dropped. No text is stored.
3. `YES <code>` or `NO <code>` goes to `ApprovalService`. An unknown, used or expired code gets a reply that
   says nothing ran. 5 wrong codes within 10 minutes pause WhatsApp approvals for 10 minutes.
4. `Name: text` goes to that bot; otherwise the default bot gets the whole text.

The ID of each handled or dropped message is kept for 30 days, so that a repeated one is handled and counted once. What a
linked owner's account writes to others is dropped without counting it. While there is no bot, the sidecar keeps the
owner's message. An answer goes to WhatsApp when its question came from there, also when a job was needed for it (these
choices are proposed by an agent).

**Which account is linked.** The owner enters the owner number on the Channels screen, which saves it with
`PUT /api/settings/whatsapp { ownerNumber }`, and chooses the default bot on the Settings screen
([ADR 0023](../../../adr/0023-choices-the-delivery-plan-makes.md)). The sidecar may link a second account for the bots, and then hears the owner number. It may instead
link the owner's own account; then only the owner's chat with their own number counts (`fromMe` and `chat`
equal to the owner number). Which to use is the owner's choice.

**Request message.** When the whole request fits one message of 4,000 characters, it holds bot, kind, reason,
full content, expiry and code. Otherwise it asks for a decision in the UI and holds no code.

**Owner decisions.** The host reserves a random six-character code for a pending request only if its complete
message fits. It keeps the code digest in the approval row and checks that the delivery went to WhatsApp.
The owner check precedes command parsing. The existing approval service checks expiry, content and state,
and records the channel. The inbox saves the incoming ID and a reply delivery together. A repeated ID gets
no second reply. Only timestamps of wrong guesses survive a restart. Five within ten minutes raise the
existing status banner until ten minutes after the fifth guess.

## Requirements

| L2 ID | Refines (L1) | Requirement |
|-------|--------------|-------------|
| `L2-046` | `L1-011` | A Node and Baileys sidecar must only pass messages between the host and WhatsApp and make no decision. |
| `L2-047` | `L1-011` | Messages from the owner's number must reach the right bot, and a WhatsApp approval must come from that number and match an open request's code. |

## Diagrams

### System context

Only the owner number is heard.

![System context — Pass WhatsApp messages through the sidecar and accept codes](diagrams/c4-context.png)

### Containers

Host and sidecar authenticate each other with a secret that exists for one run.

![Containers — Pass WhatsApp messages through the sidecar and accept codes](diagrams/c4-container.png)

### Components

The sidecar has transport parts only; every rule is in the host.

![Components — Pass WhatsApp messages through the sidecar and accept codes](diagrams/c4-component.png)

### Class structure

TypeScript classes, one in each file, mirror the protocol.

![Class structure — Pass WhatsApp messages through the sidecar and accept codes](diagrams/class-structure.png)

### Behaviour — pair and supervise

The owner scans a code shown in the UI.

![Behaviour — pair and supervise — Pass WhatsApp messages through the sidecar and accept codes](diagrams/sequence-pair.png)

### Behaviour — approve by code

The sidecar forwards the text; the host checks number, code, expiry and digest.

![Behaviour — approve by code — Pass WhatsApp messages through the sidecar and accept codes](diagrams/sequence-approve.png)
