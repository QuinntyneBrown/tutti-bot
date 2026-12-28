# 209 Recover a session at the current screen

**Status:** Open

**Type:** Slice

**Journey:** Recover an expired sign-in

**Effort:** 1

## Goal

Recover a session at the current screen.

## Links

- Parent epic [229 Recovery and lifecycle](229-recovery-and-lifecycle.md)
- [L2-041](../specs/L2.md#l2-041-screens-and-navigation) and [design](../detailed-designs/web/application-shell/README.md)

## Acceptance criteria

- [ ] L2-041 AC1 — Given a signed-in owner, when using the navigation, then each screen is reachable and has its own address.

## Definition of done

- [ ] Check requirements and trace coverage.
- [ ] Verify journey mapping.
- [ ] Check affected Magic Patterns states.
- [ ] Check HTML mocks in both themes.
- [ ] Verify component and token reuse.
- [ ] Review detailed design.
- [ ] Demonstrate a failing acceptance test, implement and run npm test.
- [ ] Update requirements, issue and epic.

## Notes

Use isolated doubles and synthetic data. Document any inapplicable steps here.
