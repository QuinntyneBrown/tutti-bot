# 257 Verify check how work is going journey end to end

**Status:** Completed

**Type:** Slice

**Journey:** Check how work is going

**Effort:** 0.25

## Goal

Audit and verify the `Check how work is going` journey against its linked L2 acceptance criteria and automated Host and Playwright E2E test suites.

## Links

- [L2-014](../specs/L2.md#l2-014-progress-questions)

## Acceptance criteria

- [x] L2-014 — Progress questions list each job with its state without a model call, work while Tutti is stopped, and allow retry after a failed query (`ProgressTests`, `progress.spec.ts`).

## Definition of done

- [x] Check requirements and trace coverage.
- [x] Verify journey mapping.
- [x] Check affected Magic Patterns states — N/A: verification slice.
- [x] Check HTML mocks in both themes — N/A: verification slice.
- [x] Verify component and token reuse — N/A: verification slice.
- [x] Review detailed design.
- [x] Run targeted Host and Playwright E2E tests.
- [x] Update requirements, issue and epic.

## Notes

- Verified `ProgressTests` and `progress.spec.ts` (3/3) passed.
- `L2-014` is `Implemented`.
