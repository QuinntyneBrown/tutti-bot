# 216 Persist the owner’s theme selection

**Status:** Completed

**Type:** Slice

**Journey:** Choose a light or dark theme

**Effort:** 1

## Goal

Persist the owner’s theme selection.

## Links

- Parent epic [230 Settings and engine capabilities](230-settings-and-engine-capabilities.md)
- [L2-043](../specs/L2.md#l2-043-design-system-use) and [design](../detailed-designs/web/application-shell/README.md)

## Acceptance criteria

- [x] L2-043 AC5 — Given no saved theme choice, when the operating system prefers light or dark, then the UI follows it, dark being the default; a chosen theme survives reload.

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
