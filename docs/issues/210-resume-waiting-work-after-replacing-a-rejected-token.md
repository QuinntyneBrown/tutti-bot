# 210 Resume waiting work after replacing a rejected token

**Status:** Completed

**Type:** Slice

**Journey:** Replace a rejected Tutti token

**Effort:** 1

## Goal

Resume waiting work after replacing a rejected token.

## Links

- Parent epic [229 Recovery and lifecycle](229-recovery-and-lifecycle.md)
- [L2-027](../specs/L2.md#l2-027-sign-in-to-tutti-with-its-own-token) and [design](../detailed-designs/engine/send-jobs/README.md)

## Acceptance criteria

- [x] L2-027 AC2 — Given a `401`, when any call gets it, then sending pauses, the owner is told to create a new token and no retry loop runs.
- [x] L2-027 AC6 — Given viewport widths of 360 (XS), 576 (SM), 768 (MD), 992 (LG) and 1200 px (XL), when the owner uses the screens for this behaviour, then the page does not scroll sideways and every control is visible, unclipped and operable.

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
