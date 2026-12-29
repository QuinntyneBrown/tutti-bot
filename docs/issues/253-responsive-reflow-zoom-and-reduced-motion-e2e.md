# 253 Verify responsive reflow across all widths, zoom, and reduced motion

**Status:** Completed

**Type:** Slice

**Journey:** Use in a narrow or zoomed window

**Effort:** 0.5

## Goal

Add `tests/e2e/journeys/responsive-reflow.spec.ts` verifying zero horizontal overflow at all 10 breakpoints (320 to 2560 px), stacking below 576 px, desktop dual-panel/navigation at 992 px+, 200% zoom reflow, text+colour status indicators, and `prefers-reduced-motion: reduce`.

## Links

- [L2-044](../specs/L2.md#l2-044-responsive-layout)
- [L2-066](../specs/L2.md#l2-066-perception-reflow-and-motion)

## Acceptance criteria

- [x] L2-044 AC1-3 — All key screens have zero horizontal overflow across 320, 575, 576, 767, 768, 991, 992, 1199, 1200, and 2560 px; panels stack below 576 px; desktop sidebar and dual panels are visible at 992 px and above.
- [x] L2-066 AC2-4 — Status indicators carry visible text as well as colour; 200% zoom / 320 px reflows without sideways scroll; `prefers-reduced-motion: reduce` suppresses non-essential motion.

## Definition of done

- [x] Check requirements and trace coverage.
- [x] Verify journey mapping.
- [x] Check affected Magic Patterns states — N/A: responsive verification slice.
- [x] Check HTML mocks in both themes — N/A: responsive verification slice.
- [x] Verify component and token reuse.
- [x] Review detailed design.
- [x] Write acceptance tests and run test suite.
- [x] Update requirements, issue and epic.

## Notes

- Verified `npx playwright test tests/e2e/journeys/responsive-reflow.spec.ts` (2/2 passed).
- `L2-044` and `L2-066` marked `Implemented`.
