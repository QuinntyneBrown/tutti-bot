# 179 Replace a rejected Tutti token

**Status:** Open

**Type:** Slice

**Journey:** Replace a rejected Tutti token

**Effort:** 0.5

## Goal

From Settings the owner gives a new token and waiting work continues.

## Links

- Parent epic [050 — Replace a rejected Tutti token](050-replace-a-rejected-tutti-token.md).
- Depends on [092](092-pause-on-a-rejected-token-and-honour-retry-after.md), [096](096-record-the-containment-check-before-any-research.md), [154](154-chat-with-bots-on-whatsapp.md).
- Requirements: [L2](../specs/L2.md) L2-027 AC2, AC6.
- Design: [design: engine/send-jobs](../detailed-designs/engine/send-jobs/README.md).
- Mocks: [dialog replace-token/default](../mocks/dialogs/replace-token/default.html), [dialog replace-token/invalid](../mocks/dialogs/replace-token/invalid.html), [dialog replace-token/busy](../mocks/dialogs/replace-token/busy.html), [dialog replace-token/certificate](../mocks/dialogs/replace-token/certificate.html), [dialog replace-token/rate-limited](../mocks/dialogs/replace-token/rate-limited.html), [settings/token-rejected](../mocks/pages/settings/token-rejected.html), [notice system-banner/danger](../mocks/notifications/system-banner/danger.html), [notice settings-toast/connected](../mocks/notifications/settings-toast/connected.html).

## Files likely to change

- `src/tutti-bot-web/projects/app/src/app/features/settings/settings-page/settings-page.ts`
- `src/tutti-bot-web/projects/app/src/app/features/settings/settings-page/settings-page.html`
- `src/tutti-bot-web/projects/app/src/app/features/settings/settings-page/settings-page.scss`
- `src/tutti-bot-web/projects/app/src/app/features/settings/replace-token-dialog/replace-token-dialog.ts` (new)
- `src/tutti-bot-web/projects/app/src/app/features/settings/replace-token-dialog/replace-token-dialog.html` (new)
- `src/tutti-bot-web/projects/app/src/app/features/settings/replace-token-dialog/replace-token-dialog.scss` (new)
- `src/tutti-bot-web/projects/app/src/app/features/settings/settings-api.ts`
- `src/TuttiBot.Host/Features/Settings/SettingsEndpoints.cs`
- `tests/e2e/pages/settings-page.ts`
- `tests/e2e/journeys/replace-token.spec.ts` (new)

## Acceptance test to write first

- File: `tests/e2e/journeys/replace-token.spec.ts`
- Test: `a new token clears the banner and sends the waiting job`
- Expected failure before the change: there is no dialog.

## Cases

- Page objects: `settings-page.ts`.
- Success: `SettingsPage.replaceToken()` resumes sending.
- Failure: A wrong token is refused and the old state stays.
- Recovery: The dialog can be retried after a failure.

## Acceptance criteria

- [ ] The test above was seen to fail for that reason and now passes.
- [ ] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [ ] L2-027 AC2 (told to create a new token): Given a `401`, when any call gets it, then sending pauses, the owner is told to create a new token and no retry loop runs.
- [ ] L2-027 AC6 (Settings): The screens this item changes are usable at 360, 576, 768, 992 and 1200 px, with no sideways scroll or clipped control.
- [ ] The screen matches the named mock states and passes the accessibility check in both themes.
- [ ] `npm ci` and `npm test` pass.
- [ ] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
