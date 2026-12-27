# 186 Keep the design system intact

**Status:** Open

**Type:** Slice

**Journey:** Choose a light or dark theme

**Effort:** 0.5

## Goal

The app keeps the Tutti design system: the lockup is named, and every screen fits every width.

## Links

- Parent epic [057 — Choose a light or dark theme](057-choose-a-light-or-dark-theme.md).
- Depends on [177](177-use-every-screen-in-a-narrow-or-zoomed-window.md).
- Requirements: [L2](../specs/L2.md) L2-043 AC1, AC2, AC3, AC6.
- Design: [design: web/application-shell](../detailed-designs/web/application-shell/README.md), [design system: app shell](../design-system/components/app-shell.html).
- Mocks: [bots/default](../mocks/pages/bots/default.html).

## Files likely to change

- `scripts/check-app-styles.test.mjs`
- `scripts/design-system-source.test.mjs`
- `tests/e2e/journeys/design-system.spec.ts` (new)
- `tests/e2e/pages/shell-page.ts`

## Acceptance test to write first

- File: `tests/e2e/journeys/design-system.spec.ts`
- Test: `the lockup reads tutti bot, is named Tutti Bot and every screen fits every width`
- Expected failure before the change: nothing asserts the lockup or sweeps the screens.

## Cases

- Page objects: `shell-page.ts`.
- Success: `ShellPage.lockup` is found by its name, and `npm run check:design-system` covers copied files, tokens and own styles.
- Failure: A planted hex colour or altered copied file fails the existing checks, each with a test.
- Recovery: Removing the planted change passes again.

## Acceptance criteria

- [ ] The test above was seen to fail for that reason and now passes.
- [ ] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [ ] L2-043 AC1: Given the copied design system and `@tutti/components`, when `npm test` runs, then every copied file matches the recorded Tutti commit or has a reason in `SOURCE.md`, and the generated tokens match `tokens.css`.
- [ ] L2-043 AC2: Given the app's own styles, when checked, then they define no colour, font or type size.
- [ ] L2-043 AC3: Given the product lockup, when shown, then it is the library's lockup reading "tutti bot", named "Tutti Bot".
- [ ] L2-043 AC6: The screens this item changes are usable at 360, 576, 768, 992 and 1200 px, with no sideways scroll or clipped control.
- [ ] The screen matches the named mock states and passes the accessibility check in both themes.
- [ ] `npm ci` and `npm test` pass.
- [ ] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
