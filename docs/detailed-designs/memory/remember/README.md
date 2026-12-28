# Save messages and turn them into memories

## Overview

A bot keeps what matters from its conversations. Architecture section 6 is a working design: save every
message, extract facts after a quiet period, compare them with what is already known, then store text with a
vector.

**memory** — short statement of a fact, preference or decision, private to one bot, with a vector

**quiet period** — 10 minutes without a message in a conversation

**vector** — 384 numbers from a local embedding model; near vectors stand for near meanings

The test scenarios for every acceptance criterion are in [tests.md](tests.md).

## Description

**Saving.** `ReceiveMessage` and `MessageOwnerHandler` store each message at once, without the model or the
index. A new message is *unprocessed* until an extraction that covers it succeeds.

**Extraction.** `ExtractionScheduler` ticks every 30 s and picks conversations quiet for 10 minutes with
unprocessed messages, skipping meeting conversations. It saves an `extraction_batches` row for the message
range and its engine request with `batch_id` in one transaction. A conversation has at
most one open batch, so a queued or running job is not sent again, and no crash leaves a batch with no job. A
failed batch waits 10 minutes, doubling to 6 hours. It leaves out untrusted messages, suppressed ones, the host's
own words, messages too long to answer and any that hold a stored secret. One `custom` job for `tutti-bot-think`
takes as many of the rest as fit the prompt budget; the next batch follows once it ended, in order (as built).
Each job is one of the bot's daily calls, so a conversation where an answer to the owner is due waits. The output schema
is a list of `{ type: fact|preference|decision, text (≤ 500), sourceMessageIds }`. The prompt tells the model
not to restate contacts, goals, prices or job states; `ExtractionFilter` also drops an item equal to a value
of those records. Messages are marked processed when their job succeeds. A failure leaves them unprocessed.

**Comparison.** For each item the host embeds the text and takes the 5 nearest memories of the same bot. With
none above the floor, the item is added without a model call. The others go to one comparison job, which
answers `add`, `replace` or `ignore` with a `memoryId`. `ComparisonApplier` accepts only an ID it offered for
that item, so another bot's ID cannot be named. A memory the owner corrected is replaced only by an item whose
sources are later owner messages. Before each write, in the same transaction, `ComparisonApplier` drops an item
that cites a suppressed message, so a deletion made while the job ran holds.

**Embedding.** `OnnxEmbeddingModel` runs `all-MiniLM-L6-v2` in the host
([ADR 0020](../../../adr/0020-embedding-model.md)): at most 256 tokens, mean pooling, length one. It checks the
digests of both files before loading. `memories` stores the vector and the model name; a model change
re-indexes.

**Unavailable model.** `IEmbeddingModel.Available` is false after a failed load. Chat continues. Extraction
waits, and corrected memories have a null vector. `Indexer` retries the load every minute, then processes the
waiting conversations and null vectors once each. The UI shows "indexing delayed" with the count of
unprocessed messages and unindexed memories.

## Requirements

| L2 ID | Refines (L1) | Requirement |
|-------|--------------|-------------|
| `L2-015` | `L1-005` | MemoryService must save every message as it happens, whether or not extraction or indexing can run. |
| `L2-016` | `L1-005` | The host must extract key facts, preferences and decisions once a conversation has been quiet for a while. |
| `L2-017` | `L1-005` | Each extracted item must be compared with the bot's existing memories and then added, used to replace one, or ignored. |
| `L2-018` | `L1-005` | Each memory must be stored with its text, vector, type, source and dates, using a local embedding model apart from the agent CLIs. |
| `L2-064` | `L1-014` | The host must save messages at once and index them later. |

## Diagrams

### System context

Vectors are computed on the laptop; extraction and comparison prompts go to the AI provider.

![System context — Save messages and turn them into memories](diagrams/c4-context.png)

### Containers

The embedding model is a library inside the host, not a service.

![Containers — Save messages and turn them into memories](diagrams/c4-container.png)

### Components

MemoryService owns every memory read and write.

![Components — Save messages and turn them into memories](diagrams/c4-component.png)

### Class structure

A memory records its model, its sources and whether the owner corrected it.

![Class structure — Save messages and turn them into memories](diagrams/class-structure.png)

### Behaviour — extract and compare after quiet

New items are added directly; similar ones are decided by one more job.

![Behaviour — extract and compare after quiet — Save messages and turn them into memories](diagrams/sequence-extract.png)

### Behaviour — model unavailable

Messages are saved at once and indexed when the model returns.

![Behaviour — model unavailable — Save messages and turn them into memories](diagrams/sequence-unavailable.png)
