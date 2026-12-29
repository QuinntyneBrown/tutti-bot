# 272 Verify learn of an unusable model answer journey end to end

**Status:** Completed

**Type:** Slice

**Journey:** Learn of an unusable model answer

**Effort:** 0.25

## Goal

Audit and verify the `Learn of an unusable model answer` journey against its linked L2 acceptance criteria and automated Host and Playwright E2E test suites.

## Links

- [L2-010](../specs/L2.md#l2-010-model-answers)
- [L2-060](../specs/L2.md#l2-060-failure-model-returns-invalid-json)

## Acceptance criteria

- [x] L2-010, L2-060 — Invalid model JSON triggers one retry, then notifies the owner with zero actions run; unclear outcomes let the owner decide (`InvalidAnswerTests`, `UnclearOutcomeTests`, `unclear.spec.ts`).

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

- Verified `InvalidAnswerTests`, `UnclearOutcomeTests` (56/56 Batch C Host run), and `unclear.spec.ts` (1/1).
- `L2-010` and `L2-060` are `Implemented`.
