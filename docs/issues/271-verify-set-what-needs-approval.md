# 271 Verify set what needs approval journey end to end

**Status:** Completed

**Type:** Slice

**Journey:** Set what needs approval

**Effort:** 0.25

## Goal

Audit and verify the `Set what needs approval` journey against its linked L2 acceptance criteria and automated Host and Playwright E2E test suites.

## Links

- [L2-034](../specs/L2.md#l2-034-policy)
- [L2-037](../specs/L2.md#l2-037-approval-expiry)

## Acceptance criteria

- [x] L2-034, L2-037 AC4 — Default policy, per-bot overrides, approval expiry settings, and refused/failed save recovery work across viewports (`ActionPolicyTests`, `PolicyApiTests`, `policy.spec.ts`).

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

- Verified `ActionPolicyTests`, `PolicyApiTests` (71/71 Batch B Host run), and `policy.spec.ts` (2/2 standalone after 6-worker contention timeout).
- `L2-034` and `L2-037` are `Implemented`.
