# 222 Verify keyboard navigation, focus and screen reader feedback

**Status:** Completed

**Type:** Slice

**Journey:** Use by keyboard or screen reader

**Effort:** 3

## Goal

Verify keyboard navigation, focus and screen reader feedback.

## Links

- Parent epic [231 Accessible Tutti screens](231-accessible-tutti-screens.md)
- [L2-065](../specs/L2.md#l2-065-keyboard-and-focus) and [design](../detailed-designs/web/application-shell/README.md)
- [L2-067](../specs/L2.md#l2-067-names-errors-and-announcements) and [design](../detailed-designs/web/application-shell/README.md)

## Acceptance criteria

- [x] L2-065 AC1 — Given any screen, when used with only the keyboard, then every action including chat, approve, decline, correct and delete can be completed.
- [x] L2-065 AC2 — Given a dialog opens, when it is shown, then focus moves into it, stays there, Escape closes it and focus returns to the trigger.
- [x] L2-065 AC3 — Given any focused control, when shown, then the design system's focus ring is visible and not hidden behind other content.
- [x] L2-065 AC4 — Given a pointer target, when measured, then it is at least 24 by 24 CSS pixels.
- [x] L2-065 AC5 — Given viewport widths of 360 (XS), 576 (SM), 768 (MD), 992 (LG) and 1200 px (XL), when the owner uses the screens for this behaviour, then the page does not scroll sideways and every control is visible, unclipped and operable.
- [x] L2-067 AC1 — Given each screen, when an automated WCAG 2.2 AA checker runs in every state, then it reports no violation.
- [x] L2-067 AC2 — Given an invalid field, when submitted, then the error is in text, linked to the field and announced.
- [x] L2-067 AC3 — Given a new reply, approval request or failure, when it appears, then it is announced politely without moving focus.
- [x] L2-067 AC4 — Given viewport widths of 360 (XS), 576 (SM), 768 (MD), 992 (LG) and 1200 px (XL), when the owner uses the screens for this behaviour, then the page does not scroll sideways and every control is visible, unclipped and operable.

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
