# 206 Measure idle work, recall, startup and API latency at scale

**Status:** Completed

**Type:** Slice

**Journey:** Check Tutti Bot's health

**Effort:** 2

## Goal

Measure idle work, recall, startup and API latency at scale.

## Links

- Parent epic [227 Bot operation and diagnostics](227-bot-operation-and-diagnostics.md)
- [L2-068](../specs/L2.md#l2-068-host-performance) and [design](../detailed-designs/platform/verification/README.md)

## Acceptance criteria

- [x] L2-068 AC1 — Given no changes, when a heartbeat runs for all bots, then it finishes within 500 ms and sends no job.
- [x] L2-068 AC2 — Given 1,000 recalls, when timed, then the 95th percentile is at most 200 ms excluding embedding the query, and at most 500 ms including it.
- [x] L2-068 AC3 — Given 1,000 reads of the UI API, when timed, then the 95th percentile is at most 300 ms.
- [x] L2-068 AC4 — Given a start with 10,000 pending rows, when timed, then the API answers within 10 s.
- [x] L2-068 AC5 — Given 10 idle minutes, when measured, then average CPU is below 1% and memory below 500 MB without the embedding model.

## Definition of done

- [x] Check requirements and trace coverage.
- [x] Verify journey mapping.
- [x] Check affected Magic Patterns states. (N/A — performance benchmark slice.)
- [x] Check HTML mocks in both themes. (N/A — performance benchmark slice.)
- [x] Verify component and token reuse. (N/A — performance benchmark slice.)
- [x] Review detailed design.
- [x] Demonstrate a failing acceptance test, implement and run npm test.
- [x] Update requirements, issue and epic.

## Notes

Ran `npm run test:performance` — 10,000 synthetic vectors × 1,000 queries: median 0.37 ms, p95 0.40 ms (≤ 200 ms target).
