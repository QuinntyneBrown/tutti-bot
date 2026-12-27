# 152 Save each delivery and send it once

**Status:** Open

**Type:** Slice

**Journey:** Chat on WhatsApp

**Effort:** 1

## Goal

Replies and notices are delivered to their channel once, across restarts.

## Links

- Parent epic [036 — Chat on WhatsApp](036-chat-on-whatsapp.md).
- Depends on [075](075-bind-each-approval-to-the-exact-content.md), [118](118-store-mail-settings-and-send-over-tls.md).
- Requirements: [L2](../specs/L2.md) L2-045 AC2, AC3, AC4.
- Design: [design: channels/route-and-email](../detailed-designs/channels/route-and-email/README.md).
- Mocks: none named; this item adds no new screen state.

## Files likely to change

- `src/TuttiBot.Application/Channels/ChannelRouter.cs` (new)
- `src/TuttiBot.Application/Channels/Delivery.cs` (new)
- `src/TuttiBot.Application/Channels/IDeliveryStore.cs` (new)
- `src/TuttiBot.Application/Channels/ChannelsModule.cs`
- `src/TuttiBot.Application/Email/EmailChannel.cs` (new)
- `src/TuttiBot.Infrastructure/Data/SqliteDeliveryStore.cs` (new)
- `src/TuttiBot.Infrastructure/Data/SqliteDeliveryStoreModule.cs` (new)
- `src/TuttiBot.Host/Background/DeliveryService.cs` (new)
- `src/TuttiBot.Host/Background/DeliveryServiceModule.cs` (new)
- `tests/TuttiBot.Host.Tests/DeliveryTests.cs` (new)

## Acceptance test to write first

- File: `tests/TuttiBot.Host.Tests/DeliveryTests.cs`
- Test: `An_undelivered_notice_is_sent_after_restart_and_a_sent_one_is_not`
- Expected failure before the change: nothing records deliveries.

## Cases

- Page objects: none; checked at the code or host boundary.
- Success: An approval request reaches the UI and the chosen channel.
- Failure: A failed delivery is kept with its state.
- Recovery: A restart sends only what was not delivered.

## Acceptance criteria

- [ ] The test above was seen to fail for that reason and now passes.
- [ ] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [ ] L2-045 AC2: Given a notice such as a failure or approval request, when delivered, then it appears in the UI and on the owner's chosen channel.
- [ ] L2-045 AC3: Given delivery fails, when recorded, then the message stays visible in the UI and its state says it was not delivered.
- [ ] L2-045 AC4: Given a restart between save and delivery, when the host starts, then an undelivered message is delivered and a delivered one is not resent.
- [ ] `npm ci` and `npm test` pass.
- [ ] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
