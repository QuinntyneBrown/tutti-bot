# 217 Explain spending and signup requests without performing them

**Status:** Completed

**Type:** Slice

**Journey:** Request spending or a sign-up

**Effort:** 1

## Goal

Explain spending and signup requests without performing them.

## Links

- Parent epic [230 Settings and engine capabilities](230-settings-and-engine-capabilities.md)
- [L2-034](../specs/L2.md#l2-034-policy) and [design](../detailed-designs/actions/gate-and-approve/README.md)
- [L2-039](../specs/L2.md#l2-039-the-host-performs-outside-actions) and [design](../detailed-designs/actions/execute-actions/README.md)

## Acceptance criteria

- [x] L2-034 AC1 — Given the default policy of ADR 0010, when a bot proposes `email.send`, `money.spend` or `account.signup`, then it asks.
- [x] L2-039 AC3 — Given `money.spend` or `account.signup` is approved, when no handler exists, then the action is Failed stating that nothing can carry it out, and nothing is spent or signed up.

## Definition of done

- [x] Check requirements and trace coverage.
- [x] Verify journey mapping.
- [x] Check affected Magic Patterns states.
- [x] Check HTML mocks in both themes.
- [x] Verify component and token reuse.
- [x] Review detailed design.
- [x] Demonstrate a failing acceptance test, implement and run npm test.
- [x] Update requirements, issue and epic.

## Notes

Use isolated doubles and synthetic data. Document any inapplicable steps here.
