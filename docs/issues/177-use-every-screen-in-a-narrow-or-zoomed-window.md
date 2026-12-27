# 177 Use every screen in a narrow or zoomed window

**Status:** Open

**Type:** Slice

**Journey:** Use in a narrow or zoomed window

**Effort:** 1

## Goal

Every screen reflows at all widths and 200% text, with contrast, status text and reduced motion.

## Links

- Parent epic [048 — Use in a narrow or zoomed window](048-use-in-a-narrow-or-zoomed-window.md).
- Depends on [138](138-open-a-jobs-detail.md), [146](146-open-one-action-log-entry.md), [169](169-end-a-meeting-and-read-its-minutes.md), [171](171-check-tutti-bots-health.md), [176](176-use-every-screen-by-keyboard-and-screen-reader.md).
- Requirements: [L2](../specs/L2.md) L2-041 AC5; L2-044 AC1, AC2, AC3; L2-066 AC1, AC2, AC3, AC4, AC5; L2-069 AC4.
- Design: [design: web/application-shell](../detailed-designs/web/application-shell/README.md), [design system: app shell](../design-system/components/app-shell.html).
- Mocks: [chat/default](../mocks/pages/chat/default.html), [approvals/default](../mocks/pages/approvals/default.html).

## Files likely to change

- `tests/e2e/journeys/responsive.spec.ts` (new)
- `tests/e2e/journeys/support/viewports.ts` (new)
- `tests/e2e/pages/shell-page.ts`

## Acceptance test to write first

- File: `tests/e2e/journeys/responsive.spec.ts`
- Test: `no screen scrolls sideways at 320 to 2560 px or 200 percent text`
- Expected failure before the change: screens are not swept.

## Cases

- Page objects: `shell-page.ts`.
- Success: Each route passes at every width; two panels stack below 576 px and sit side by side from 992 px.
- Failure: A planted fixed-width element fails.
- Recovery: Resizing back restores the layout.

## Acceptance criteria

- [ ] The test above was seen to fail for that reason and now passes.
- [ ] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [ ] L2-044 AC1: Given widths of 320, 575, 576, 767, 768, 991, 992, 1199, 1200 and 2560 px, when each screen is opened, then the page does not scroll sideways.
- [ ] L2-044 AC2: Given a width below 576 px, when a screen with two panels is shown, then the panels stack.
- [ ] L2-044 AC3: Given a width of 992 px or more, when list and detail screens are shown, then both panels are visible.
- [ ] L2-066 AC1: Given dark and light themes, when measured, then text contrast is at least 4.5:1, large text and meaningful non-text parts at least 3:1.
- [ ] L2-066 AC2: Given any status, when shown, then it has text or an icon with text as well as colour.
- [ ] L2-066 AC3: Given a width of 320 CSS pixels or 200% text size, when used, then content reflows without loss or two-way scrolling.
- [ ] L2-066 AC4: Given the reduced-motion setting, when on, then no non-essential animation plays.
- [ ] L2-066 AC5: The screens this item changes are usable at 360, 576, 768, 992 and 1200 px, with no sideways scroll or clipped control.
- [ ] L2-041 AC5: The screens this item changes are usable at 360, 576, 768, 992 and 1200 px, with no sideways scroll or clipped control.
- [ ] L2-069 AC4: The screens this item changes are usable at 360, 576, 768, 992 and 1200 px, with no sideways scroll or clipped control.
- [ ] The screen matches the named mock states and passes the accessibility check in both themes.
- [ ] `npm ci` and `npm test` pass.
- [ ] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

Fix any failure in the owning screen; split the fix if the patch would exceed the limit.

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
