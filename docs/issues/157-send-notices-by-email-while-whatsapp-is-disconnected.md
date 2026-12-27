# 157 Send notices by email while WhatsApp is disconnected

**Status:** Open

**Type:** Slice

**Journey:** Get notices when WhatsApp disconnects

**Effort:** 1

## Goal

A disconnection is shown with its time and notices go once by email.

## Links

- Parent epic [039 — Get notices when WhatsApp disconnects](039-get-notices-when-whatsapp-disconnects.md).
- Depends on [125](125-pause-proactive-work-when-the-agent-is-signed-out-or-at-its-limit.md), [154](154-chat-with-bots-on-whatsapp.md), [156](156-set-up-email-notices-on-the-channels-screen.md).
- Requirements: [L2](../specs/L2.md) L2-063 AC1, AC2, AC3, AC4, AC5; L2-072 AC3.
- Design: [design: channels/whatsapp](../detailed-designs/channels/whatsapp/README.md), [design: channels/route-and-email](../detailed-designs/channels/route-and-email/README.md).
- Mocks: [channels/whatsapp-down](../mocks/pages/channels/whatsapp-down.html), [bots/whatsapp-down](../mocks/pages/bots/whatsapp-down.html), [chat/whatsapp-down](../mocks/pages/chat/whatsapp-down.html), [health/whatsapp-down](../mocks/pages/health/whatsapp-down.html), [notice phone-message/email-fallback](../mocks/notifications/phone-message/email-fallback.html).

## Files likely to change

- `src/TuttiBot.Application/Channels/WhatsAppState.cs`
- `src/TuttiBot.Application/Channels/ChannelRouter.cs`
- `src/TuttiBot.Application/Status/WhatsAppStatusSource.cs` (new)
- `src/TuttiBot.Application/Channels/ChannelsModule.cs`
- `tests/TuttiBot.Host.Tests/WhatsAppDownTests.cs` (new)
- `tests/e2e/journeys/whatsapp-down.spec.ts` (new)
- `tests/e2e/pages/shell-page.ts`

## Acceptance test to write first

- File: `tests/TuttiBot.Host.Tests/WhatsAppDownTests.cs`
- Test: `A_notice_due_while_disconnected_goes_by_email_once_without_a_code`
- Expected failure before the change: it stays pending.

## Cases

- Page objects: `shell-page.ts`.
- Success: `ShellPage.banner('whatsapp')` shows the time.
- Failure: With no channel the notice stays marked undelivered.
- Recovery: After reconnection nothing emailed is resent.

## Acceptance criteria

- [ ] The test above was seen to fail for that reason and now passes.
- [ ] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [ ] L2-063 AC1: Given the sidecar reports disconnected or stops answering for 60 s, when detected, then the UI shows it with the time.
- [ ] L2-063 AC2: Given disconnection and configured email, when a WhatsApp notice is due, then it is sent by email once, without an approval code.
- [ ] L2-063 AC3: Given neither channel works, when a notice is due, then it stays in the UI marked undelivered.
- [ ] L2-063 AC4: Given reconnection, when detected, then the state clears and messages already emailed are not resent.
- [ ] L2-063 AC5: The screens this item changes are usable at 360, 576, 768, 992 and 1200 px, with no sideways scroll or clipped control.
- [ ] L2-072 AC3 (WhatsApp disconnects): Given each of the six rows of the failure table, when its test runs, then the stated behaviour is observed.
- [ ] The screen matches the named mock states and passes the accessibility check in both themes.
- [ ] `npm ci` and `npm test` pass.
- [ ] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

This is the "WhatsApp disconnects" failure row. Mark it `FailureRow`.

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
