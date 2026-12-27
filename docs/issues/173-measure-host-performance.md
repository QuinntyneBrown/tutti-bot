# 173 Measure host performance

**Status:** Open

**Type:** Operations

**Journey:** Check Tutti Bot's health

**Effort:** 1

## Goal

Heartbeat, recall, API, start and idle budgets are measured with synthetic data.

## Links

- Parent epic [044 — Check Tutti Bot's health](044-check-tutti-bots-health.md).
- Depends on [106](106-recall-only-this-bots-memories.md), [121](121-reload-unfinished-work-at-start.md).
- Requirements: [L2](../specs/L2.md) L2-068 AC1, AC2, AC3, AC4, AC5.
- Design: [design: platform/verification](../detailed-designs/platform/verification/README.md).
- Mocks: none named; this item adds no new screen state.

## Files likely to change

- `tests/TuttiBot.Performance/Program.cs`
- `tests/TuttiBot.Performance/TuttiBot.Performance.csproj`

## Acceptance test to write first

- File: `tests/TuttiBot.Performance/Program.cs`
- Test: `a start with 10,000 pending rows answers within 10 s`
- Expected failure before the change: only the vector search is measured.

## Cases

- Page objects: none; checked at the code or host boundary.
- Success: Each measurement prints its value and passes its budget.
- Failure: A planted delay fails.
- Recovery: A second run starts from an empty folder.

## Acceptance criteria

- [ ] The test above was seen to fail for that reason and now passes.
- [ ] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [ ] L2-068 AC1: Given no changes, when a heartbeat runs for all bots, then it finishes within 500 ms and sends no job.
- [ ] L2-068 AC2: Given 1,000 recalls, when timed, then the 95th percentile is at most 200 ms excluding embedding the query, and at most 500 ms including it.
- [ ] L2-068 AC3: Given 1,000 reads of the UI API, when timed, then the 95th percentile is at most 300 ms.
- [ ] L2-068 AC4: Given a start with 10,000 pending rows, when timed, then the API answers within 10 s.
- [ ] L2-068 AC5: Given 10 idle minutes, when measured, then average CPU is below 1% and memory below 500 MB without the embedding model.
- [ ] `npm ci` and `npm test` pass.
- [ ] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

Keep the long idle measurement out of `npm test`; run it with `npm run test:performance`.

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
