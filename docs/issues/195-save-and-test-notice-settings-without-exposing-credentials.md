# 195 Save and test notice settings without exposing credentials

**Status:** Open

**Type:** Slice

**Journey:** Set up email notices

**Effort:** 1

## Goal

Save and test notice settings without exposing credentials.

## Links

- Parent epic [225 Owner communications](225-owner-communications.md)
- [L2-048](../specs/L2.md#l2-048-email) and [design](../detailed-designs/channels/route-and-email/README.md)
- [L2-050](../specs/L2.md#l2-050-secrets-in-the-credential-store) and [design](../detailed-designs/security/sign-in-and-secrets/README.md)

## Acceptance criteria

- [ ] L2-048 AC6 — Given viewport widths of 360 (XS), 576 (SM), 768 (MD), 992 (LG) and 1200 px (XL), when the owner uses the screens for this behaviour, then the page does not scroll sideways and every control is visible, unclipped and operable.
- [ ] L2-050 AC1 — Given a configured product, when its files, database, logs, command lines and UI responses are searched for the synthetic secrets, then none is found.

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
