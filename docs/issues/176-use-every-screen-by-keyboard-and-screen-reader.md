# 176 Use every screen by keyboard and screen reader

**Status:** Open

**Type:** Slice

**Journey:** Use by keyboard or screen reader

**Effort:** 1

## Goal

Every screen and state passes keyboard, focus, target size and WCAG checks.

## Links

- Parent epic [047 — Use by keyboard or screen reader](047-use-by-keyboard-or-screen-reader.md).
- Depends on [129](129-add-and-stop-watched-items.md), [142](142-delete-a-memory-from-the-screen.md), [143](143-set-what-needs-approval.md), [145](145-read-and-filter-the-action-log.md), [157](157-send-notices-by-email-while-whatsapp-is-disconnected.md), [160](160-delete-a-shared-record.md).
- Requirements: [L2](../specs/L2.md) L2-065 AC1, AC2, AC3, AC4, AC5; L2-067 AC1, AC2, AC3, AC4.
- Design: [design: web/application-shell](../detailed-designs/web/application-shell/README.md), [design system: dialog](../design-system/components/dialog.html).
- Mocks: none named; this item adds no new screen state.

## Files likely to change

- `tests/e2e/journeys/accessibility.spec.ts` (new)
- `tests/e2e/journeys/keyboard.spec.ts` (new)
- `tests/e2e/pages/shell-page.ts`
- `package.json`

## Acceptance test to write first

- File: `tests/e2e/journeys/accessibility.spec.ts`
- Test: `every route in each state reports no WCAG 2.2 AA violation`
- Expected failure before the change: no automated checker runs.

## Cases

- Page objects: `shell-page.ts`.
- Success: Keyboard-only paths complete chat, approve, decline, correct and delete.
- Failure: A planted unlabelled field fails; an invalid field's error is linked and announced.
- Recovery: Escape closes a dialog and focus returns.

## Acceptance criteria

- [ ] The test above was seen to fail for that reason and now passes.
- [ ] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [ ] L2-065 AC1: Given any screen, when used with only the keyboard, then every action including chat, approve, decline, correct and delete can be completed.
- [ ] L2-065 AC2: Given a dialog opens, when it is shown, then focus moves into it, stays there, Escape closes it and focus returns to the trigger.
- [ ] L2-065 AC3: Given any focused control, when shown, then the design system's focus ring is visible and not hidden behind other content.
- [ ] L2-065 AC4: Given a pointer target, when measured, then it is at least 24 by 24 CSS pixels.
- [ ] L2-065 AC5: The screens this item changes are usable at 360, 576, 768, 992 and 1200 px, with no sideways scroll or clipped control.
- [ ] L2-067 AC1: Given each screen, when an automated WCAG 2.2 AA checker runs in every state, then it reports no violation.
- [ ] L2-067 AC2: Given an invalid field, when submitted, then the error is in text, linked to the field and announced.
- [ ] L2-067 AC3: Given a new reply, approval request or failure, when it appears, then it is announced politely without moving focus.
- [ ] L2-067 AC4: The screens this item changes are usable at 360, 576, 768, 992 and 1200 px, with no sideways scroll or clipped control.
- [ ] `npm ci` and `npm test` pass.
- [ ] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

Adds `@axe-core/playwright`. Fix any failure in the owning screen; split the fix if the patch would exceed the limit.

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
