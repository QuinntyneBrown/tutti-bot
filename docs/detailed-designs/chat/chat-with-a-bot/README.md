# Chat with a bot and ask how work is going

## Overview

The owner talks to each bot in the web UI and on WhatsApp. Every message is saved as it arrives and wakes the
bot. A question about progress is different: the host answers it from saved state, with no model call.

**progress question** — the text "How's it going?" in any case, with or without punctuation or the apostrophe,
or the progress button

**reply delay** — time from the owner's message to the delivered reply

The test scenarios for every acceptance criterion are in [tests.md](tests.md).

## Description

**Receiving.** `ReceiveMessage` stores the message with `bot_id`, `conversation_id`, `sender`, `channel`,
time and, for WhatsApp, `external_id`, in one transaction with the wake-up. Only then does the API answer.
Text over 4,000 characters is saved whole, raises no wake-up and gets a host reply that asks for at most 4,000.
Such a message is marked `too_long` and enters no prompt, neither as recent history nor in extraction.
The message routes of the UI and the sidecar accept bodies up to 256 KiB, which holds the longest WhatsApp
message. A paused bot or one at its limit saves the message and adds a `reason` line.

**Replying.** The model proposes `message.owner`. Its handler saves the reply, marked untrusted when the
wake-up is tainted, and gives it to `ChannelRouter`. The mark never clears on a message.

**Progress.** `ProgressQuestion.Matches` normalises the text: lower case, letters only, so that `howsitgoing`
matches. `ProgressReport` lists the bot's unfinished and recent engine requests and actions: queued, running,
waiting for approval, done and failed, each with Tutti's `waiting.message`. Recent means the last 24 hours, and
at most 20 entries are listed. Replies to the owner are left out, because the chat shows them. If Tutti is
unreachable it adds "last read at" and the time. The answer is a host message whose `progress` column holds the
list as it was; its text says the same for a channel that shows no list. A job raised from a chat carries `conversation_id`, and its end posts the result
there.

**Delay.** `ReplyTiming` records, for each reply, `queued_ms` (Tutti `createdAt` to `startedAt`), `run_ms`,
`host_ms` and `total_ms`. Diagnostics shows median and 95th percentile against 20 s and 60 s. Until a real
Tutti has been measured, the screen and reports state "unmeasured";
`tools/measure-thinking.mjs` is how the owner measures it.

**API.** `GET /api/bots/{id}/messages?before=<id>&limit=50`, `POST /api/bots/{id}/messages`,
`POST /api/bots/{id}/progress`, `GET /api/diagnostics/latency`, and `GET /api/events` for new messages.

**UI.** `ChatPage` with `chat-transcript`, `chat-bubble`, `chat-composer` and `reply-status`. Text binds by
interpolation only; the app uses no `innerHTML`. The transcript loads 50 messages and earlier pages on scroll.

## Requirements

| L2 ID | Refines (L1) | Requirement |
|-------|--------------|-------------|
| `L2-013` | `L1-004` | The owner must be able to chat with each bot, every message must be saved as it arrives, and every message must wake the bot. |
| `L2-014` | `L1-004` | The host must answer a question about progress from the saved state of its jobs. |
| `L2-070` | `L1-016` | The delay of a chat reply through a Tutti job must be measured. |

## Diagrams

### System context

The owner reaches a bot from the browser or a phone.

![System context — Chat with a bot and ask how work is going](diagrams/c4-context.png)

### Containers

Both channels save into the same conversation.

![Containers — Chat with a bot and ask how work is going](diagrams/c4-container.png)

### Components

Progress questions never reach the model.

![Components — Chat with a bot and ask how work is going](diagrams/c4-component.png)

### Class structure

A message carries its channel and its untrusted mark.

![Class structure — Chat with a bot and ask how work is going](diagrams/class-structure.png)

### Behaviour — send a message

The message is stored before the UI hears that it was sent.

![Behaviour — send a message — Chat with a bot and ask how work is going](diagrams/sequence-message.png)

### Behaviour — ask how it is going

The answer comes from rows the follower keeps.

![Behaviour — ask how it is going — Chat with a bot and ask how work is going](diagrams/sequence-progress.png)
