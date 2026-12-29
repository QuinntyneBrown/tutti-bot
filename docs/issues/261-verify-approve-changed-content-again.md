# 261 Verify approve changed content again journey end to end

**Status:** Completed

**Type:** Slice

**Journey:** Approve changed content again

**Effort:** 0.25

## Goal

Audit and verify the `Approve changed content again` journey against its linked L2 acceptance criteria and automated Host and Playwright E2E test suites.

## Links

- [L2-036](../specs/L2.md#l2-036-approval-matches-exact-content)
- [L2-042](../specs/L2.md#l2-042-approval-screen)

## Acceptance criteria

- [x] L2-036 AC2, L2-042 AC2 — Changed content voids the previous approval hash, refuses execution, and shows the new request in full (`ChangedContentTests`, `approve.spec.ts`).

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

- Verified `ChangedContentTests` (included in 62/62 Batch A Host run) and `approve.spec.ts` (2/2).
- `L2-036` and `L2-042` are `Implemented`.
