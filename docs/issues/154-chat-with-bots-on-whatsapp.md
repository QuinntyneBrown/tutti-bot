# 154 Chat with bots on WhatsApp

**Status:** Completed

**Type:** Slice

**Journey:** Chat on WhatsApp

**Effort:** 1

## Goal

The owner's `Name: text` reaches that bot and the reply returns on WhatsApp and in the UI.

## Links

- Parent epic [036 — Chat on WhatsApp](036-chat-on-whatsapp.md).
- Depends on [095](095-show-the-connection-and-profiles-on-settings.md), [151](151-pair-whatsapp.md), [152](152-save-each-delivery-and-send-it-once.md).
- Requirements: [L2](../specs/L2.md) L2-045 AC1; L2-047 AC1, AC2.
- Design: [design: channels/whatsapp](../detailed-designs/channels/whatsapp/README.md), [ADR 0023](../adr/0023-choices-the-delivery-plan-makes.md).
- Mocks: [channels/default](../mocks/pages/channels/default.html), [notice phone-message/default](../mocks/notifications/phone-message/default.html), [notice phone-message/progress](../mocks/notifications/phone-message/progress.html), [notice phone-message/paused](../mocks/notifications/phone-message/paused.html), [notice phone-message/too-long](../mocks/notifications/phone-message/too-long.html).

## Files likely to change

- `src/TuttiBot.Application/Channels/WhatsAppInbound.cs` (new)
- `src/TuttiBot.Application/Channels/WhatsAppChannel.cs` (new)
- `src/TuttiBot.Application/Channels/OwnerNumber.cs` (new)
- `src/TuttiBot.Host/Features/Sidecar/SidecarEndpoints.cs`
- `src/TuttiBot.Host/Features/Channels/WhatsAppSettingsEndpoints.cs` (new)
- `src/TuttiBot.Infrastructure/Data/SqliteSentMessageStore.cs` (new)
- `src/TuttiBot.Infrastructure/Data/SqliteSentMessageStoreModule.cs` (new)
- `src/tutti-bot-web/projects/app/src/app/features/channels/whatsapp-panel/whatsapp-panel.ts`
- `src/tutti-bot-web/projects/app/src/app/features/channels/whatsapp-panel/whatsapp-panel.html`
- `src/tutti-bot-web/projects/app/src/app/features/channels/whatsapp-panel/whatsapp-panel.scss`
- `src/tutti-bot-web/projects/app/src/app/features/settings/default-bot/default-bot.ts` (new)
- `src/tutti-bot-web/projects/app/src/app/features/settings/default-bot/default-bot.html` (new)
- `src/tutti-bot-web/projects/app/src/app/features/settings/default-bot/default-bot.scss` (new)
- `src/tutti-bot-web/projects/app/src/app/features/settings/settings-api.ts`
- `tests/TuttiBot.Host.Tests/WhatsAppInboundTests.cs` (new)

## Acceptance test to write first

- File: `tests/TuttiBot.Host.Tests/WhatsAppInboundTests.cs`
- Test: `A_message_from_another_number_is_dropped_and_not_stored`
- Expected failure before the change: inbound answers 503.

## Cases

- Page objects: none; checked at the code or host boundary.
- Success: Prefix picks the bot; none picks the default bot.
- Failure: Other numbers and groups are counted and not stored.
- Recovery: A repeated delivery is handled once.

## Acceptance criteria

- [x] The test above was seen to fail because every try was answered 503, so it waited in vain, and now passes.
- [x] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [x] L2-047 AC1: Given the owner sends `Name: text`, when received, then that bot gets it; without a prefix the default bot gets it.
- [x] L2-047 AC2: Given a message from any other number or a group, when received, then it is dropped, counted and its text is not stored.
- [x] L2-045 AC1: Given a reply to a UI chat, when delivered, then it appears in that chat; given a WhatsApp conversation, then it goes to WhatsApp and also appears in the UI.
- [x] The Channels screen matches the named mock state and passes the accessibility check in both themes. The paused and too-long messages have the words of the mocks; the progress answer keeps those of the chat.
- [x] `npm ci` and `npm test` pass (run where IPv6 is absent, so the two IPv6 cases of `StartFailureTests` could not run).
- [x] The change is UTF-8 text, tests included, with no binary file. It is 62 KiB: it was committed directly, so the 24 KiB limit for patches passed between jobs was not needed.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
