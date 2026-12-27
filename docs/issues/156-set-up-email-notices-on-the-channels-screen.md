# 156 Set up email notices on the Channels screen

**Status:** Open

**Type:** Slice

**Journey:** Set up email notices

**Effort:** 1

## Goal

The owner saves and tests email settings and chooses email for notices.

## Links

- Parent epic [038 — Set up email notices](038-set-up-email-notices.md).
- Depends on [151](151-pair-whatsapp.md), [152](152-save-each-delivery-and-send-it-once.md).
- Requirements: [L2](../specs/L2.md) L2-048 AC6; L2-050 AC1.
- Design: [design: channels/route-and-email](../detailed-designs/channels/route-and-email/README.md), [design system: settings section](../design-system/components/settings-section.html).
- Mocks: [channels/default](../mocks/pages/channels/default.html), [channels/loading](../mocks/pages/channels/loading.html), [channels/empty](../mocks/pages/channels/empty.html), [channels/error](../mocks/pages/channels/error.html), [channels/offline](../mocks/pages/channels/offline.html), [channels/focus](../mocks/pages/channels/focus.html), [channels/no-channel](../mocks/pages/channels/no-channel.html), [channels/email-saving](../mocks/pages/channels/email-saving.html), [channels/email-invalid](../mocks/pages/channels/email-invalid.html), [channels/email-failed](../mocks/pages/channels/email-failed.html), [channels/tls-error](../mocks/pages/channels/tls-error.html), [notice channels-toast/success](../mocks/notifications/channels-toast/success.html), [notice channels-toast/email-saved](../mocks/notifications/channels-toast/email-saved.html).

## Files likely to change

- `src/tutti-bot-web/projects/app/src/app/features/channels/channels-page/channels-page.ts`
- `src/tutti-bot-web/projects/app/src/app/features/channels/channels-page/channels-page.html`
- `src/tutti-bot-web/projects/app/src/app/features/channels/channels-page/channels-page.scss`
- `src/tutti-bot-web/projects/app/src/app/features/channels/email-form/email-form.ts` (new)
- `src/tutti-bot-web/projects/app/src/app/features/channels/email-form/email-form.html` (new)
- `src/tutti-bot-web/projects/app/src/app/features/channels/email-form/email-form.scss` (new)
- `src/tutti-bot-web/projects/app/src/app/features/channels/channels-api.ts` (new)
- `tests/e2e/pages/channels-page.ts`
- `tests/e2e/journeys/email-settings.spec.ts` (new)

## Acceptance test to write first

- File: `tests/e2e/journeys/email-settings.spec.ts`
- Test: `saved settings are tested and the password is never shown again`
- Expected failure before the change: the screen says "Not built yet".

## Cases

- Page objects: `channels-page.ts`.
- Success: `ChannelsPage.saveEmail()` and test succeed against the fake server at every width.
- Failure: A server without valid TLS shows why and nothing is sent.
- Recovery: A failed save keeps the form.

## Acceptance criteria

- [ ] The test above was seen to fail for that reason and now passes.
- [ ] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [ ] L2-048 AC6: The screens this item changes are usable at 360, 576, 768, 992 and 1200 px, with no sideways scroll or clipped control.
- [ ] L2-050 AC1 (smtp): Given a configured product, when its files, database, logs, command lines and UI responses are searched for the synthetic secrets, then none is found.
- [ ] The screen matches the named mock states and passes the accessibility check in both themes.
- [ ] `npm ci` and `npm test` pass.
- [ ] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
