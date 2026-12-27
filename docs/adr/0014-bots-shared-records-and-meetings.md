# ADR 0014: Agents files, shared records and meetings

**Status:** Proposed by an agent. The owner has not accepted it.
**Date:** 2026-12-27

## Context

The architecture names an agents file, shared records and meetings without defining how they are made.

## Decision

- The owner can pause a bot. A paused bot saves messages but is not woken, which suspends section 3's rule that a chat message always wakes it, at the owner's request.
- Prompts are limited to 24,000 characters (ADR 0015), so an agents file holds at most 8,000, a purpose 2,000, a message 4,000, and a bot has at most 10 active goals. Longer transcripts are processed in parts.
- An agents file is a Markdown file of standing instructions for one bot, edited by the owner in the UI.
- Contacts, entities and life events are ordinary records. The owner edits them; a bot writes them through `records.write`. Each records who wrote it and from which source. Life events have a date and involve contacts; a due follow-up is a date on a record.
- A meeting is a conversation the owner starts with two or more bots. The owner ends it. Bots answer one at a time in a set order, each turn within its own limits. One job then writes the minutes from the transcript. Each bot that took part extracts its own memories from the whole transcript.
- A bot prompt in a meeting holds only that bot's private data and the transcript.
- All bots can read all minutes.

## Reasons

This is the smallest design that matches the data model in section 5 and keeps private memories private.

## Consequences

What a bot says in a meeting can carry its memories to the others through the transcript. The UI says so when the owner starts a meeting.
