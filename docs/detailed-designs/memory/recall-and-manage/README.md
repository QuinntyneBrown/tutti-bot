# Recall, view, correct and delete memories

## Overview

Before each thinking step the bot recalls the few memories closest to the matter at hand. One bot never
reaches another's memories. The owner sees every memory, corrects wrong ones and deletes unwanted ones.

**recall** — search of one bot's memories by vector similarity

**similarity floor** — least similarity a memory needs to be recalled, 0.10 by default

**suppressed message** — message whose memory the owner deleted, left out of later extraction and prompts

The test scenarios for every acceptance criterion are in [tests.md](tests.md).

## Description

**Recall.** `MemoryService.RecallAsync(BotScope scope, string query)` embeds the current message and changes,
reads the bot's vectors through `IMemoryVectorIndex` and returns at most 8 above the floor, best first
([ADR 0019](../../../adr/0019-vector-search.md)). On this computer 10,000 vectors took at most 39 ms at the 95th
percentile. With no model, the step runs without memories and the UI says so.

**Isolation.** Every memory method takes a `BotScope`. Its constructor is internal to the application layer,
and only `BotRunner` and the owner API's route resolver create one, from the wake-up row or the route's bot
ID. Model output and request bodies carry no bot ID that reaches a memory method. The API looks a memory up
by bot and ID, so another bot's ID answers `404`.

**Correct.** `PUT /api/bots/{botId}/memories/{id}` rejects empty text, saves it, sets `owner_corrected`, clears
the untrusted mark and
recomputes the vector in the same transaction. Without the model the old vector is removed and `Indexer` fills
it later.

**Delete.** `DELETE` removes text and vector with `secure_delete` on, then truncates the write-ahead log, and
records the source message IDs in `suppressed_messages`, without content. `ContextBuilder` and extraction
leave those messages out. No other copy of the text stays in the product: a model request's body and result
are cleared once handled, step answers are cleared when their wake-up is done, and each
open request whose prompt holds the memory, an earlier text of it or one of its source messages is withdrawn: its
body and result are erased at once, its job is looked up if the send ended unclearly and then cancelled, and the
prompt is built again with the next `rebuild` number, which leaves `attempt` for the invalid-answer retry. Also the pre-migration copy of the database is removed after a successful upgrade. The dialog states that the chat message remains and that prompts already sent stay
in Tutti's history and with the AI provider.

**UI.** `MemoriesPage` lists 50 a page, the last changed first (proposed by an agent), with text, type, source and both dates, with `memory-correct-dialog`
and `memory-delete-dialog`.

## Requirements

| L2 ID | Refines (L1) | Requirement |
|-------|--------------|-------------|
| `L2-019` | `L1-005` | MemoryService must recall the few most relevant memories of the bot before each thinking step. |
| `L2-020` | `L1-005` | Every memory query must filter by bot ID inside MemoryService, and no caller outside the host's own bot context can supply a bot ID. |
| `L2-021` | `L1-005` | The owner must be able to view a bot's memories with their type, source and dates, and correct their text. |
| `L2-022` | `L1-005` | The owner must be able to delete a memory, and deletion must remove it from recall for good. |

## Diagrams

### System context

The owner manages memories; recalled ones leave the laptop inside prompts.

![System context — Recall, view, correct and delete memories](diagrams/c4-context.png)

### Containers

Search happens in the host over rows of one bot.

![Containers — Recall, view, correct and delete memories](diagrams/c4-container.png)

### Components

The bot filter is inside the service and its index.

![Components — Recall, view, correct and delete memories](diagrams/c4-component.png)

### Class structure

No method takes a bare bot ID.

![Class structure — Recall, view, correct and delete memories](diagrams/class-structure.png)

### Behaviour — recall before a step

At most eight memories of this bot enter the prompt.

![Behaviour — recall before a step — Recall, view, correct and delete memories](diagrams/sequence-recall.png)

### Behaviour — correct and delete

A correction is re-indexed, and a deletion also suppresses its source messages.

![Behaviour — correct and delete — Recall, view, correct and delete memories](diagrams/sequence-manage.png)
