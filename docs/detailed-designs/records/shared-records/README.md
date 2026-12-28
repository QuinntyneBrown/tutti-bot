# Keep shared contacts, entities and life events

## Overview

Some things belong to the owner's world and not to one bot: people, organisations and places, and dated events.
All bots read them. They are ordinary records, not memories, because they need exact answers.

**entity** — named organisation, place or thing that is not a person

**life event** — dated event with a title and the contacts involved

**defined query** — named, parameterised read that the host implements; the model supplies only values

The test scenarios for every acceptance criterion are in [tests.md](tests.md).

## Description

**Domain.** `Contact`, `Entity` and `LifeEvent` each hold `WrittenBy` (the owner or a bot), `Source`,
`WrittenAt`, `Untrusted` and an optional `FollowUp` date with the bots that follow it, at least one and the
default bot unless chosen. A due follow-up wakes those bots through `FollowUpCheck`. A write from a tainted
wake-up sets `Untrusted` until `POST /api/records/{id}/confirm`.

**Queries.** `RecordQueryCatalog` is the only read path for bots.

| Name | Arguments | Returns |
| --- | --- | --- |
| `contacts.search` | `text` | contacts whose name or notes match |
| `contacts.events` | `contactId` | that contact's life events |
| `entities.search` | `text` | entities |
| `events.between` | `from`, `to` | life events in the range |
| `followups.due` | `days` | records due within the days |
| `minutes.list` | `since` | minutes |

Each returns at most 50 rows and `remaining`. Arguments are bound SQL parameters; text for `LIKE` is escaped.
`records.query` results are appended to the next step's prompt. An unknown name or any SQL is invalid and
runs nothing. Writes go only through `records.write` and, after approval, `records.delete`.

**UI.** `RecordsPage` with tabs for contacts, entities and life events, a drawer that shows writer, source,
follow-up and events, and dialogs for create, edit and delete.

**Owner API.** GET /api/records/{kind} takes a literal search and a zero-based offset, returning 50
rows plus the remaining count and choices of bots and contacts. POST to the same collection creates
a record. PUT and DELETE on the item require the displayed writing time. Confirmation also checks that
time in the write transaction. An edit retains the warning until the explicit confirmation. A stale
view must reload. Bot queries retain their own limits and never reach these owner routes.

## Requirements

| L2 ID | Refines (L1) | Requirement |
|-------|--------------|-------------|
| `L2-023` | `L1-006` | All bots must share contacts, entities and life events, stored as ordinary records that the owner can create, edit and delete. |
| `L2-024` | `L1-006` | Bots must read shared data only through defined, parameterised queries and write it only through actions. |

## Diagrams

### System context

The owner and the bots share the records; no record leaves except inside prompts.

![System context — Keep shared contacts, entities and life events](diagrams/c4-context.png)

### Containers

Both the owner API and the gate write the same tables.

![Containers — Keep shared contacts, entities and life events](diagrams/c4-container.png)

### Components

The model reaches records through the catalog and the gate only.

![Components — Keep shared contacts, entities and life events](diagrams/c4-component.png)

### Class structure

The three record types share provenance and follow-up.

![Class structure — Keep shared contacts, entities and life events](diagrams/class-structure.png)

### Behaviour — read and write through the gate

The model names a query; the host runs it and feeds the rows to the next step.

![Behaviour — read and write through the gate — Keep shared contacts, entities and life events](diagrams/sequence-query.png)
