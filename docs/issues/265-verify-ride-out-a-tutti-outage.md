# 265 Verify ride out a Tutti outage journey end to end

**Status:** Completed

**Type:** Slice

**Journey:** Ride out a Tutti outage

**Effort:** 0.25

## Goal

Audit and verify the `Ride out a Tutti outage` journey against its linked L2 acceptance criteria and automated Host and Playwright E2E test suites.

## Links

- [L2-058](../specs/L2.md#l2-058-failure-tutti-is-stopped)

## Acceptance criteria

- [x] L2-058 — A stopped Tutti shows one banner on every screen, holds pending sends without losing them, and sends them once Tutti returns (`OutageTests`, `outage.spec.ts`).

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

- Verified `OutageTests` (included in 62/62 Batch A Host run) and `outage.spec.ts` (1/1).
- `L2-058` is `Implemented`.
