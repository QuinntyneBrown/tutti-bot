# 252 Verify keyboard navigation, focus management, and screen reader feedback

**Status:** Completed

**Type:** Slice

**Journey:** Use by keyboard or screen reader

**Effort:** 0.5

## Goal

Add `tests/e2e/journeys/keyboard-accessibility.spec.ts` verifying keyboard-only flows, dialog focus trapping, Escape dismissal, focus return, visible focus rings, minimum 24x24px pointer targets, field error linkage, polite live-region announcements, and WCAG 2.2 AA compliance in both themes.

## Links

- [L2-065](../specs/L2.md#l2-065-keyboard-and-focus)
- [L2-067](../specs/L2.md#l2-067-names-errors-and-announcements)

## Acceptance criteria

- [x] L2-065 AC1-4 — Primary tasks (create bot, send chat, approve/decline, correct memory) work by keyboard only; dialogs trap focus, close on Escape, and return focus; focus rings are visible; primary pointer targets are >= 24x24 px.
- [x] L2-067 AC1-3 — Automated WCAG 2.2 AA passes in dark and light themes; invalid fields link error text accessibly; updates announce politely without stealing focus.

## Definition of done

- [x] Check requirements and trace coverage.
- [x] Verify journey mapping.
- [x] Check affected Magic Patterns states — N/A: accessibility verification slice.
- [x] Check HTML mocks in both themes — N/A: accessibility verification slice.
- [x] Verify component and token reuse.
- [x] Review detailed design.
- [x] Write acceptance tests and run test suite.
- [x] Update requirements, issue and epic.

## Notes

- Verified `npx playwright test tests/e2e/journeys/keyboard-accessibility.spec.ts` (2/2 passed).
- `L2-065` and `L2-067` marked `Implemented`.
