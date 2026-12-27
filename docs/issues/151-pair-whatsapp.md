# 151 Pair WhatsApp

**Status:** Open

**Type:** Slice

**Journey:** Set up WhatsApp

**Effort:** 1

## Goal

The owner sees the QR code, scans it and sees connected, and can disconnect.

## Links

- Parent epic [035 — Set up WhatsApp](035-set-up-whatsapp.md).
- Depends on [090](090-check-and-keep-the-tutti-token.md), [150](150-keep-the-sidecar-closed-plain-and-encrypted.md).
- Requirements: [L2](../specs/L2.md) L2-046 AC1, AC7.
- Design: [design: channels/whatsapp](../detailed-designs/channels/whatsapp/README.md), [design system: qr code](../design-system/components/qr-code.html).
- Mocks: [channels/default](../mocks/pages/channels/default.html), [channels/pairing](../mocks/pages/channels/pairing.html), [channels/pairing-loading](../mocks/pages/channels/pairing-loading.html), [channels/pairing-failed](../mocks/pages/channels/pairing-failed.html), [channels/pairing-expired](../mocks/pages/channels/pairing-expired.html), [dialog navigation/default](../mocks/dialogs/navigation/default.html), [notice channels-toast/reconnected](../mocks/notifications/channels-toast/reconnected.html).

## Files likely to change

- `src/TuttiBot.Host/Features/Channels/WhatsAppEndpoints.cs` (new)
- `src/TuttiBot.Application/Channels/WhatsAppPairing.cs` (new)
- `src/TuttiBot.Infrastructure/Channels/HttpWhatsAppSidecar.cs`
- `src/tutti-bot-web/projects/app/src/app/features/channels/channels-page/channels-page.ts`
- `src/tutti-bot-web/projects/app/src/app/features/channels/channels-page/channels-page.html`
- `src/tutti-bot-web/projects/app/src/app/features/channels/channels-page/channels-page.scss`
- `src/tutti-bot-web/projects/app/src/app/features/channels/whatsapp-panel/whatsapp-panel.ts` (new)
- `src/tutti-bot-web/projects/app/src/app/features/channels/whatsapp-panel/whatsapp-panel.html` (new)
- `src/tutti-bot-web/projects/app/src/app/features/channels/whatsapp-panel/whatsapp-panel.scss` (new)
- `src/tutti-bot-web/projects/app/src/app/features/channels/whatsapp-api.ts` (new)
- `tests/e2e/pages/channels-page.ts` (new)
- `tests/e2e/journeys/pairing.spec.ts` (new)

## Acceptance test to write first

- File: `tests/e2e/journeys/pairing.spec.ts`
- Test: `the code is shown and then the connected state, with the fake sidecar`
- Expected failure before the change: there is no pairing route.

## Cases

- Page objects: `channels-page.ts`.
- Success: `ChannelsPage.startPairing()` shows code then connected.
- Failure: A failed or expired pairing says so.
- Recovery: A new code can be asked for.

## Acceptance criteria

- [ ] The test above was seen to fail for that reason and now passes.
- [ ] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [ ] L2-046 AC1: Given setup, when the owner starts pairing, then the UI shows the code to scan and then the connected state.
- [ ] L2-046 AC7: The screens this item changes are usable at 360, 576, 768, 992 and 1200 px, with no sideways scroll or clipped control.
- [ ] The screen matches the named mock states and passes the accessibility check in both themes.
- [ ] `npm ci` and `npm test` pass.
- [ ] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
