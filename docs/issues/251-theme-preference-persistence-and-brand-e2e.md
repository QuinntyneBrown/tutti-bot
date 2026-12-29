# 251 Verify OS theme following, toggle persistence, and brand lockup

**Status:** Completed

**Type:** Slice

**Journey:** Choose a light or dark theme

**Effort:** 0.25

## Goal

Add `tests/e2e/journeys/theme.spec.ts` to verify OS `prefers-color-scheme` following, theme toggle persistence across reload, brand lockup text/name, and accessibility in both themes, alongside the design-token style lint check.

## Links

- [L2-043](../specs/L2.md#l2-043-design-system-use)

## Acceptance criteria

- [x] L2-043 AC2 — App styles declare no custom colour, font, or type size (`scripts/check-app-styles.test.mjs`).
- [x] L2-043 AC3 — The brand lockup renders "tutti bot" and is named "Tutti Bot".
- [x] L2-043 AC5 — Without a saved choice the UI follows OS light/dark preference; toggling persists across reload.
- [x] L2-043 AC6 — Theme controls remain usable across every viewport width and pass accessibility checks in both themes.

## Definition of done

- [x] Check requirements and trace coverage.
- [x] Verify journey mapping.
- [x] Check affected Magic Patterns states — N/A: verification test slice.
- [x] Check HTML mocks in both themes — N/A: verification test slice.
- [x] Verify component and token reuse.
- [x] Review detailed design.
- [x] Write acceptance tests and run test suite.
- [x] Update requirements, issue and epic.

## Notes

- Verified `node --test scripts/design-system-source.test.mjs scripts/check-app-styles.test.mjs` (10/10 passed) and `npx playwright test tests/e2e/journeys/theme.spec.ts` (1/1 passed).
- `L2-043` marked `Implemented`.
