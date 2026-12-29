# 256 Verify approve an action journey end to end

**Status:** Completed

**Type:** Slice

**Journey:** Approve an action

**Effort:** 0.25

## Goal

Audit and verify the `Approve an action` journey against its linked L2 acceptance criteria and automated Host and Playwright E2E test suites.

## Links

- [L2-033](../specs/L2.md#l2-033-actions-in-a-fixed-shape)
- [L2-035](../specs/L2.md#l2-035-action-states)
- [L2-036](../specs/L2.md#l2-036-approval-matches-exact-content)
- [L2-042](../specs/L2.md#l2-042-approval-screen)

## Acceptance criteria

- [x] L2-033 — Actions validate shape, policy, and handler isolation (`ActionRegistryTests`, `ApprovalGateTests`, `TuttiBot.Architecture.Tests`).
- [x] L2-035, L2-036, L2-042 — Waiting requests show exact content without truncation, double-approve runs once, changed content refuses execution, and failed answers keep requests retryable (`approve.spec.ts`, `approvals-read.spec.ts`).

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

- Verified `ApprovalGateTests`, `ActionRegistryTests`, `approve.spec.ts` (2/2), and `approvals-read.spec.ts` (2/2) all passed.
- Linked L2 requirements are all `Implemented`.
