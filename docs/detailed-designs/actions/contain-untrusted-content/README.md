# Contain untrusted content

## Overview

Research jobs read pages that may hold hostile instructions, and every thinking job reads research results,
files and messages. Four measures limit the harm: restricted agent profiles, a rule that tainted outside
actions ask, data that stays local except where stated, and validation of every input.

**restricted profile** — Tutti agent profile that the owner configures with fixed arguments:
`tutti-bot-think` may write its output file only; `tutti-bot-research` may also read the web

**containment check** — manual test by the owner that a configured profile refuses shell, file and tool access

The test scenarios for every acceptance criterion are in [tests.md](tests.md).

## Description

**Profiles.** Thinking, extraction, comparison and minutes jobs require `agent:tutti-bot-think`; research
requires `agent:tutti-bot-research`. `JobFactory` sets the capability from the purpose, and no path removes it.
While a job waits with `missing-capabilities`, `ProfileInstructions` shows the arguments of
[ADR 0017](../../../adr/0017-research-limits.md) and [ADR 0004](../../../adr/0004-thinking-through-tutti-jobs.md).

**Containment check.** `SettingsPage` shows, for each CLI, the steps and the probe
`node tools/probe-research-limits.mjs`. The owner records the pass with the CLI and date. Without it,
`ResearchRunHandler` and research wake-ups send nothing and the owner is told once a day. Changing the Tutti
address clears the record.

**What the profiles do not stop.** ADR 0017 lists it: Claude Code opened `https://127.0.0.1`, either CLI can
send prompt text out in a URL or search, and Codex still loads the owner's `~/.codex/AGENTS.md`. So a research
prompt holds only the question and the needed watch fields, and the screen names these limits.

**Untrusted data.** The mark is set on web results, watched files, senders other than the owner and everything
made while such text was in a prompt, and on every result of a `job.run` or `photos.edit` job. Goals, notes,
minutes, records, messages and memories each have the mark. `AtSignFilter` and the data delimiters of
[think](../../wake-cycle/think/README.md) apply. Research results are stored with their addresses in
`research_results`, never as messages of the owner, and extraction skips them. The gate's taint rule is in
[gate and approve](../gate-and-approve/README.md).

**Local data.** The host listens on loopback only and calls three outside places: Tutti, the SMTP server and
the sidecar, which alone calls WhatsApp. The UI bundles its fonts and scripts. `DataStatement` is shown in
Setup and stored as acknowledged before the first job; `EngineSender` refuses to send without it. The data
folder is owner-only.

**Validation.** Each type of the domain holds the sizes and ranges of its own values, and `BodyLimits` those of
the routes. Kestrel refuses bodies over 64 KiB on the UI API
and over 256 KiB on the two message routes; callbacks may be 320 KiB. Every boundary maps input to a typed request and validates
it before use: API, sidecar events, Tutti answers, watched file names and model output. SQL is parameterised.
`ProcessRunner` starts the sidecar with an argument list and no shell. Errors are problem details with a code,
with no stack trace, secret or prompt.

## Requirements

| L2 ID | Refines (L1) | Requirement |
|-------|--------------|-------------|
| `L2-051` | `L1-012` | Thinking, memory, minutes and research jobs must run only under the restricted Tutti profiles `tutti-bot-think` and `tutti-bot-research`. |
| `L2-052` | `L1-012` | Web content must be treated as data: it cannot approve an action, change a bot's purpose or be saved as something the owner said, and it cannot cause an outside action by itself. |
| `L2-053` | `L1-012` | The UI, database and vectors must stay on the laptop, and the owner must be told that prompts, including recalled memories, go to the AI provider. |
| `L2-054` | `L1-012` | Every input from the UI, WhatsApp, the sidecar, Tutti, files and models must be validated for type, size and range before use. |

## Diagrams

### System context

Web pages reach only the restricted research agent, and private data stays on the laptop apart from prompts.

![System context — Contain untrusted content](diagrams/c4-context.png)

### Containers

Each boundary of the host validates what crosses it.

![Containers — Contain untrusted content](diagrams/c4-container.png)

### Components

Marking, filtering and gating are separate classes, so each can be tested alone.

![Components — Contain untrusted content](diagrams/c4-component.png)

### Class structure

The profile follows from the purpose of a request.

![Class structure — Contain untrusted content](diagrams/class-structure.png)

### Behaviour — research a hostile page

Even if the agent obeys the page, its words come back as data and any outside action asks.

![Behaviour — research a hostile page — Contain untrusted content](diagrams/sequence-research.png)
