# 255 Expand performance suite to cover all ADR 0011 targets

**Status:** Completed

**Type:** Slice

**Journey:** Check Tutti Bot's health

**Effort:** 0.5

## Goal

Expand `tests/TuttiBot.Performance/Program.cs` to measure all five ADR 0011 targets against temporary folders and synthetic data: 10k-row startup time, 20-bot idle heartbeat tick (with zero jobs sent), 1,000 exact vector recalls over 10,000 vectors, 1,000 UI API reads, and process memory/CPU sanity.

## Links

- [L2-068](../specs/L2.md#l2-068-host-performance)
- [ADR 0011](../adr/0011-schedules-limits-and-performance.md)

## Acceptance criteria

- [x] L2-068 AC1 — Idle heartbeat across 20 bots completes within 500 ms and submits 0 jobs.
- [x] L2-068 AC2 — 1,000 exact vector recalls over 10,000 384-dim vectors complete within 200 ms at p95.
- [x] L2-068 AC3 — 1,000 UI API reads complete within 300 ms at p95.
- [x] L2-068 AC4 — Host startup with 10,000 seeded rows answers `/api/health` within 10 s.
- [x] L2-068 AC5 — Process working-set memory stays below 500 MB (without embedding model) and idle CPU is reported.

## Definition of done

- [x] Check requirements and trace coverage.
- [x] Verify journey mapping.
- [x] Check affected Magic Patterns states — N/A: performance benchmark console app.
- [x] Check HTML mocks in both themes — N/A: performance benchmark console app.
- [x] Verify component and token reuse — N/A: performance benchmark console app.
- [x] Review detailed design.
- [x] Implement benchmarks and run `npm run test:performance`.
- [x] Update requirements, issue and epic.

## Notes

`npm run test:performance` (Release) output:
- Startup with 10,000 rows: `582.1 ms` (limit `10000 ms`)
- Idle heartbeat (20 bots): `18.2 ms`, jobs sent `0` (limit `500 ms`, `0` jobs)
- Best 8 of 10,000 vectors in memory: median `0.88 ms`, p95 `1.48 ms` (limit `200 ms`)
- UI API reads (1,000): median `0.43 ms`, p95 `0.77 ms` (limit `300 ms`)
- Memory working set: `103.6 MB` (limit `500 MB`), 500 ms post-load idle CPU sample: `4.58%` across 12 cores.
