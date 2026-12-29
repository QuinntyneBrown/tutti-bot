# 262 Verify find a request expired journey end to end

**Status:** Completed

**Type:** Slice

**Journey:** Find a request expired

**Effort:** 0.25

## Goal

Audit and verify the `Find a request expired` journey against its linked L2 acceptance criteria and automated Host and Playwright E2E test suites.

## Links

- [L2-037](../specs/L2.md#l2-037-approval-expiry)

## Acceptance criteria

- [x] L2-037 — Expired requests expire before any approval, show their expired state, and offer no Approve action (`ExpiryTests`, `expired.spec.ts`).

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

- Verified `ExpiryTests` (included in 62/62 Batch A Host run) and `expired.spec.ts` (1/1).
- `L2-037` is `Implemented`.
