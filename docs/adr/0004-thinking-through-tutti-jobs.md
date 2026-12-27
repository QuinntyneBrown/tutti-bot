# ADR 0004: Think through short Tutti jobs and measure the delay first

**Status:** Proposed by an agent. The owner has not accepted it.
**Date:** 2026-12-27

## Context

Architecture section 4 cites this record. Tutti calls signed-in agent CLIs, not a model API, so each thinking step is a queued job. The delay has not been measured.

## Decision

- Each thinking, extraction and comparison step is a `custom` job with a JSON `output.schema`, a time limit of 300 s, high priority for chat and normal priority otherwise.
- The host records for every such job the time queued, the time running and the time from the owner's message to the delivered reply.
- The first engineering task is a measurement harness. Automated tests run it against the Tutti test double and check only the host's own overhead. The owner runs it against a real Tutti.
- Proposed acceptable chat reply delay with a free computer: median 20 s, 95th percentile 60 s. These numbers are a target to check, not a measurement.
- The UI shows the message as received at once, and shows Tutti's waiting reason while the job waits.

## Reasons

The architecture names the delay as the first thing to test. A visible state keeps a slow reply from looking lost.

## Consequences

If the measured delay misses the target, the owner decides between accepting it and changing how bots think. A direct model API is outside the architecture.
