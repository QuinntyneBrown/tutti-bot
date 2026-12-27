# 153 Show what was not delivered

**Status:** Open

**Type:** Slice

**Journey:** Chat on WhatsApp

**Effort:** 1

## Goal

The UI marks an undelivered message and offers to send it again.

## Links

- Parent epic [036 — Chat on WhatsApp](036-chat-on-whatsapp.md).
- Depends on [152](152-save-each-delivery-and-send-it-once.md).
- Requirements: [L2](../specs/L2.md) L2-045 AC3, AC5.
- Design: [design: channels/route-and-email](../detailed-designs/channels/route-and-email/README.md).
- Mocks: [chat/delivery-failed](../mocks/pages/chat/delivery-failed.html), [notice default](../mocks/pages/notifications/default.html), [notice focus](../mocks/pages/notifications/focus.html), [notice toast/approval](../mocks/notifications/toast/approval.html), [notice toast/warning](../mocks/notifications/toast/warning.html), [notice toast/danger](../mocks/notifications/toast/danger.html), [notice toast/stacked](../mocks/notifications/toast/stacked.html), [notice phone-message/email-notice](../mocks/notifications/phone-message/email-notice.html), [notice phone-message/notice-failure](../mocks/notifications/phone-message/notice-failure.html), [notice phone-message/notice-limit](../mocks/notifications/phone-message/notice-limit.html), [notice phone-message/notice-signed-out](../mocks/notifications/phone-message/notice-signed-out.html), [notice phone-message/notice-tutti-stopped](../mocks/notifications/phone-message/notice-tutti-stopped.html).

## Files likely to change

- `src/TuttiBot.Host/Features/Chat/MessageView.cs`
- `src/tutti-bot-web/projects/app/src/app/features/chat/chat-transcript/chat-transcript.ts`
- `src/tutti-bot-web/projects/app/src/app/features/chat/chat-transcript/chat-transcript.html`
- `src/tutti-bot-web/projects/app/src/app/features/chat/chat-transcript/chat-transcript.scss`
- `src/tutti-bot-web/projects/app/src/app/features/chat/message.ts`
- `tests/e2e/pages/chat-page.ts`
- `tests/e2e/journeys/undelivered.spec.ts` (new)

## Acceptance test to write first

- File: `tests/e2e/journeys/undelivered.spec.ts`
- Test: `an undelivered reply says so and stays visible`
- Expected failure before the change: the message looks delivered.

## Cases

- Page objects: `chat-page.ts`.
- Success: `ChatPage` shows the state at every width.
- Failure: A second Try again does not send twice.
- Recovery: After delivery the mark clears without a reload.

## Acceptance criteria

- [ ] The test above was seen to fail for that reason and now passes.
- [ ] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [ ] L2-045 AC3: Given delivery fails, when recorded, then the message stays visible in the UI and its state says it was not delivered.
- [ ] L2-045 AC5: The screens this item changes are usable at 360, 576, 768, 992 and 1200 px, with no sideways scroll or clipped control.
- [ ] The screen matches the named mock states and passes the accessibility check in both themes.
- [ ] `npm ci` and `npm test` pass.
- [ ] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
