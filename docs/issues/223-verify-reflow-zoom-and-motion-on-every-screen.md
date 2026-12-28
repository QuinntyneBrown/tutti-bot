# 223 Verify reflow, zoom and motion on every screen

**Status:** Completed

**Type:** Slice

**Journey:** Use in a narrow or zoomed window

**Effort:** 3

## Goal

Verify reflow, zoom and motion on every screen.

## Links

- Parent epic [231 Accessible Tutti screens](231-accessible-tutti-screens.md)
- [L2-041](../specs/L2.md#l2-041-screens-and-navigation) and [design](../detailed-designs/web/application-shell/README.md)
- [L2-044](../specs/L2.md#l2-044-responsive-layout) and [design](../detailed-designs/web/application-shell/README.md)
- [L2-066](../specs/L2.md#l2-066-perception-reflow-and-motion) and [design](../detailed-designs/web/application-shell/README.md)
- [L2-069](../specs/L2.md#l2-069-ui-performance) and [design](../detailed-designs/web/application-shell/README.md)

## Acceptance criteria

- [x] L2-041 AC5 — Given viewport widths of 360 (XS), 576 (SM), 768 (MD), 992 (LG) and 1200 px (XL), when the owner uses the screens for this behaviour, then the page does not scroll sideways and every control is visible, unclipped and operable.
- [x] L2-044 AC1 — Given widths of 320, 575, 576, 767, 768, 991, 992, 1199, 1200 and 2560 px, when each screen is opened, then the page does not scroll sideways.
- [x] L2-044 AC2 — Given a width below 576 px, when a screen with two panels is shown, then the panels stack.
- [x] L2-044 AC3 — Given a width of 992 px or more, when list and detail screens are shown, then both panels are visible.
- [x] L2-066 AC1 — Given dark and light themes, when measured, then text contrast is at least 4.5:1, large text and meaningful non-text parts at least 3:1.
- [x] L2-066 AC2 — Given any status, when shown, then it has text or an icon with text as well as colour.
- [x] L2-066 AC3 — Given a width of 320 CSS pixels or 200% text size, when used, then content reflows without loss or two-way scrolling.
- [x] L2-066 AC4 — Given the reduced-motion setting, when on, then no non-essential animation plays.
- [x] L2-066 AC5 — Given viewport widths of 360 (XS), 576 (SM), 768 (MD), 992 (LG) and 1200 px (XL), when the owner uses the screens for this behaviour, then the page does not scroll sideways and every control is visible, unclipped and operable.
- [x] L2-069 AC4 — Given viewport widths of 360 (XS), 576 (SM), 768 (MD), 992 (LG) and 1200 px (XL), when the owner uses the screens for this behaviour, then the page does not scroll sideways and every control is visible, unclipped and operable.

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
