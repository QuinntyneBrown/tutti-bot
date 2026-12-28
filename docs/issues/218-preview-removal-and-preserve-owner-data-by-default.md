# 218 Preview removal and preserve owner data by default

**Status:** Completed

**Type:** Slice

**Journey:** Uninstall Tutti Bot

**Effort:** 2

## Goal

Preview removal and preserve owner data by default.

## Links

- Parent epic [230 Settings and engine capabilities](230-settings-and-engine-capabilities.md)
- [L2-055](../specs/L2.md#l2-055-install-and-start-on-windows) and [design](../detailed-designs/platform/install-and-start/README.md)
- [L2-056](../specs/L2.md#l2-056-install-and-start-on-macos) and [design](../detailed-designs/platform/install-and-start/README.md)

## Acceptance criteria

- [x] L2-055 AC5 — Given uninstall, when run without the remove-data option, then the task and program files are removed and data remains.
- [x] L2-056 AC4 — Given an upgrade or uninstall, when run, then data is kept unless the owner asks to remove it.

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
