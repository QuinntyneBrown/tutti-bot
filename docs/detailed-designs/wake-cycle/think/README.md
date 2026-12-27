# Build the prompt and take one thinking step

## Overview

A bot thinks through a short Tutti job, because Tutti calls signed-in agent CLIs and not a model API
([ADR 0004](../../../adr/0004-thinking-through-tutti-jobs.md)). The host builds the prompt, asks for JSON with a
schema and checks the answer before any action is considered.

**context** — text the model receives for one step, at most 24,000 characters

**untrusted text** — web, file or third-party text, or anything made while such text was in a prompt

Measured on this repository's synthetic decision, the CLI alone took a median of 3.7 s on Claude and 5.2 s on
Codex in the lean profile. Tutti's queue time is unmeasured.

The test scenarios for every acceptance criterion are in [tests.md](tests.md).

## Description

**ContextBuilder** assembles sections in a fixed order. `PromptBudget` trims from the lowest priority up.

| Order | Section | Dropped |
| --- | --- | --- |
| 1 | security instructions and answer schema | never |
| 2 | agents file, purpose | never |
| 3 | owner's current message | never |
| 4 | active goals without notes | never |
| 4a | the last 3 notes of each active goal, 200 characters each | older first |
| 5 | changes | oldest last |
| 6 | contacts named, follow-ups and life events within 14 days, watch items due | after older state |
| 7 | current state: unfinished jobs and open requests | older first |
| 8 | recalled memories, at most 8 | lowest rank first |
| 9 | last 20 messages | oldest first |

The budget is measured on the text after filtering. The fixed rows hold at most about 20,000 characters; if
they still exceed the budget, the step is refused and the owner is told.

Untrusted parts are written as `<<data id="n" source="…">> … <<end n>>`, where `n` is random for each prompt
and any `<<` in the text is escaped. `AtSignFilter` replaces every `@` with `(at)` in all text the host did
not write itself ([ADR 0017](../../../adr/0017-research-limits.md)). `SecretGuard` refuses a prompt that holds
any stored secret value. If any included item is untrusted, the wake-up is marked `Tainted`. A research-time
wake-up leaves out all untrusted items, including unconfirmed watch items and earlier research.
History holding a secret is dropped. `PromptBudget` and `AtSignFilter` are in `ContextBuilder`; the diagram is stale.

**Thinker** sends one `custom` job with `requiredCapabilities: ["agent:tutti-bot-think"]`,
`timeLimitSeconds: 300` and this output schema.

```json
{ "type": "object", "additionalProperties": false, "required": ["actions", "more"],
  "properties": {
    "actions": { "type": "array", "maxItems": 10, "items": {
      "type": "object", "additionalProperties": false, "required": ["kind", "values", "reason"],
      "properties": { "kind": { "type": "string" }, "values": { "type": "object" },
        "reason": { "type": "string", "maxLength": 500 } } } },
    "more": { "type": "boolean" } } }
```

`AnswerValidator` parses the output again, checks it against the schema and passes each `values` object to the
validator of its kind. An invalid answer runs none of its actions. `AnswerRetryPolicy` retries once with a
new key; a second failure ends the wake-up and tells the owner.

The profile runs Claude Code with tools limited to writing the output file, in the arguments of
[ADR 0004](../../../adr/0004-thinking-through-tutti-jobs.md). Codex CLI is the alternative. `agy` is not used.

## Requirements

| L2 ID | Refines (L1) | Requirement |
|-------|--------------|-------------|
| `L2-009` | `L1-003` | ContextBuilder must assemble the agents file, purpose, goals, recalled memories, the last 20 messages of the conversation, current state, shared records and the changes, with each untrusted part marked as data with its source. |
| `L2-010` | `L1-003` | Thinker must ask for the next step as a Tutti job with a JSON schema and validate the answer in the host before any action is considered. |

## Diagrams

### System context

The prompt leaves the laptop through the agent CLI to the AI provider.

![System context — Build the prompt and take one thinking step](diagrams/c4-context.png)

### Containers

Only the host builds prompts, from its own database.

![Containers — Build the prompt and take one thinking step](diagrams/c4-container.png)

### Components

Filtering sits between the sources and the job.

![Components — Build the prompt and take one thinking step](diagrams/c4-component.png)

### Class structure

Each section states whether it is trusted and how it may be trimmed.

![Class structure — Build the prompt and take one thinking step](diagrams/class-structure.png)

### Behaviour — one thinking step

The answer is checked twice, by Tutti against the schema and by the host.

![Behaviour — one thinking step — Build the prompt and take one thinking step](diagrams/sequence-step.png)
