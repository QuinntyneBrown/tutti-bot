# Hold meetings between bots and keep minutes

## Overview

The owner can put two or more bots in one conversation. When the meeting ends, the host stores one set of
minutes, and each bot that took part extracts its own memories from the whole transcript.

**turn** — one bot's answer to the latest owner message, in a fixed order

**minutes** — summary of one meeting, stored once and readable by every bot

The test scenarios for every acceptance criterion are in [tests.md](tests.md).

## Description

**Meeting.** `Meeting` is `Open`, `Processing` or `Done`, with ordered participants and its own conversation.
`StartMeeting` needs two or more bots. The start dialog warns that what a bot says can carry its memories to
the others.

**Turns.** An owner message raises a `MeetingTurn` wake-up for the first participant; its end raises the next.
A turn's prompt holds that bot's private data and the transcript only. A bot that is paused, at its limit or
blocked is skipped, and the transcript records the reason.

**Ending.** `EndMeeting` sets `Processing`. A minutes job runs over the transcript, in ordered parts when it
exceeds the budget, then a joining job writes one record. `minutes.meeting_id` is unique. The job counts
against the first participant with a call left; with none, the meeting stays in `Processing` until midnight.
For each participant the host runs extraction and comparison over every part, leaving out untrusted turns, and
records progress in `meeting_parts`, keyed `(meeting, bot, part)`, so a restart repeats nothing. Minutes of a
transcript with an untrusted turn carry the mark. When all keys are done the meeting is `Done`.

## Requirements

| L2 ID | Refines (L1) | Requirement |
|-------|--------------|-------------|
| `L2-025` | `L1-006` | The owner must be able to hold a meeting with two or more bots, after which the minutes are stored once and each bot that took part keeps its own memories of the whole meeting. |

## Diagrams

### System context

The owner chairs; each turn is one thinking job.

![System context — Hold meetings between bots and keep minutes](diagrams/c4-context.png)

### Containers

The transcript is a conversation in the shared part of the database.

![Containers — Hold meetings between bots and keep minutes](diagrams/c4-container.png)

### Components

Processing reuses the memory feature for each participant.

![Components — Hold meetings between bots and keep minutes](diagrams/c4-component.png)

### Class structure

Minutes belong to the meeting; memories belong to each bot.

![Class structure — Hold meetings between bots and keep minutes](diagrams/class-structure.png)

### Behaviour — hold and close a meeting

Bots answer one at a time, and processing is keyed so it repeats nothing.

![Behaviour — hold and close a meeting — Hold meetings between bots and keep minutes](diagrams/sequence-meeting.png)
