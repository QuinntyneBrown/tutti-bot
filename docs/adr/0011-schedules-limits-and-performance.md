# ADR 0011: Schedules, limits and performance targets

**Status:** Proposed by an agent. The owner has not accepted it.
**Date:** 2026-12-27

## Context

The architecture names timers, research times, step and call limits and stalled jobs without values, and sets no performance target.

## Decision

| Setting | Default | Range |
| --- | --- | --- |
| Heartbeat interval per bot | 5 min | 1 to 60 min |
| Steps per wake-up (one thinking call and its actions) | 8 | 1 to 20 |
| Daily calls per bot (every job that calls a model, retries included) | 200 | 0 to 2000 |
| Stalled: running without status or output | 30 min | 5 to 240 min |
| Stalled: queued and waiting | 10 min | 1 to 240 min |
| Engine retry delay | 5 s, doubling to 5 min | fixed |
| Time limit, thinking and memory jobs | 300 s | fixed |
| Time limit, research and other jobs | 1800 s | 60 to 14,400 s |

Research times are local clock times. A time skipped by a clock change runs at the next minute that exists; a repeated time runs once. The daily limit resets at local midnight.

Performance targets, measured on a computer with 8 GB of memory and 4 cores, with 20 bots and 10,000 memories per bot: a heartbeat with no changes within 500 ms; recall within 200 ms and UI API reads within 300 ms at the 95th percentile; an event becomes a wake-up within 2 s; host start within 10 s; idle CPU below 1%; host memory below 500 MB without the embedding model.

## Reasons

Requirements need numbers that a test can check. These keep cost and noise low for one owner.

## Consequences

All values are proposals. The owner can change them.
