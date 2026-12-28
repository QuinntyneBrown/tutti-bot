# 224 Check component, token and theme consistency across routes

**Status:** Open

**Type:** Slice

**Journey:** Choose a light or dark theme

**Effort:** 2

## Goal

Check component, token and theme consistency across routes.

## Links

- Parent epic [231 Accessible Tutti screens](231-accessible-tutti-screens.md)
- [L2-043](../specs/L2.md#l2-043-design-system-use) and [design](../detailed-designs/web/application-shell/README.md)

## Acceptance criteria

- [ ] L2-043 AC1 — Given the copied design system and `@tutti/components`, when `npm test` runs, then every copied file matches the recorded Tutti commit or has a reason in `SOURCE.md`, and the generated tokens match `tokens.css`.
- [ ] L2-043 AC2 — Given the app's own styles, when checked, then they define no colour, font or type size.
- [ ] L2-043 AC3 — Given the product lockup, when shown, then it is the library's lockup reading "tutti bot", named "Tutti Bot".
- [ ] L2-043 AC6 — Given viewport widths of 360 (XS), 576 (SM), 768 (MD), 992 (LG) and 1200 px (XL), when the owner uses the screens for this behaviour, then the page does not scroll sideways and every control is visible, unclipped and operable.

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
