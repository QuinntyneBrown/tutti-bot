# 153 Show what was not delivered

**Status:** Completed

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

- [x] The test above was seen to fail for that reason, with the mark switched off in the finished screen, and now passes.
- [x] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [x] L2-045 AC3: Given delivery fails, when recorded, then the message stays visible in the UI and its state says it was not delivered.
- [x] L2-045 AC5: The screens this item changes are usable at 360, 576, 768, 992 and 1200 px, with no sideways scroll or clipped control.
- [x] The screen matches the named chat state and passes the accessibility check in both themes. The toasts and outside notices follow the named mocks, but use the words the host already says in the chat and its banners, so some differ from the mocks.
- [x] `npm ci` and `npm test` pass (run where IPv6 is absent, so the two IPv6 cases of `StartFailureTests` could not run).
- [x] The change is UTF-8 text, tests included, with no binary file. It is 61 KiB: it was committed directly, so the 24 KiB limit for patches passed between jobs was not needed.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
