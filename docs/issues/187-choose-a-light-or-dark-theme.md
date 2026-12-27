# 187 Choose a light or dark theme

**Status:** Open

**Type:** Slice

**Journey:** Choose a light or dark theme

**Effort:** 0.5

## Goal

The theme follows the system until chosen, then stays after reload.

## Links

- Parent epic [057 — Choose a light or dark theme](057-choose-a-light-or-dark-theme.md).
- Depends on [185](185-handle-an-unavailable-credential-store.md).
- Requirements: [L2](../specs/L2.md) L2-043 AC5.
- Design: [design: web/application-shell](../detailed-designs/web/application-shell/README.md).
- Mocks: [settings/default](../mocks/pages/settings/default.html).

## Files likely to change

- `src/tutti-bot-web/projects/app/src/app/features/settings/settings-page/settings-page.ts`
- `src/tutti-bot-web/projects/app/src/app/features/settings/settings-page/settings-page.html`
- `src/tutti-bot-web/projects/app/src/app/features/settings/settings-page/settings-page.scss`
- `src/tutti-bot-web/projects/app/src/app/features/settings/theme-select/theme-select.ts` (new)
- `src/tutti-bot-web/projects/app/src/app/features/settings/theme-select/theme-select.html` (new)
- `src/tutti-bot-web/projects/app/src/app/features/settings/theme-select/theme-select.scss` (new)
- `src/tutti-bot-web/projects/app/src/app/core/theme/theme.ts` (new)
- `tests/e2e/pages/settings-page.ts`
- `tests/e2e/journeys/theme.spec.ts` (new)

## Acceptance test to write first

- File: `tests/e2e/journeys/theme.spec.ts`
- Test: `with no choice a light system gives light, and a chosen theme survives reload`
- Expected failure before the change: Settings has no theme control.

## Cases

- Page objects: `settings-page.ts`.
- Success: `SettingsPage.chooseTheme('light')` persists.
- Failure: An unknown stored value falls back to the system.
- Recovery: Reload keeps the choice.

## Acceptance criteria

- [ ] The test above was seen to fail for that reason and now passes.
- [ ] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [ ] L2-043 AC5: Given no saved theme choice, when the operating system prefers light or dark, then the UI follows it, dark being the default; a chosen theme survives reload.
- [ ] The screen matches the named mock states and passes the accessibility check in both themes.
- [ ] `npm ci` and `npm test` pass.
- [ ] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
