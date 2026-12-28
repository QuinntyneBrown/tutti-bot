# 194 Decide one exact request by WhatsApp

**Status:** Completed

**Type:** Slice

**Journey:** Decide a request on WhatsApp

**Effort:** 2

## Goal

Decide one exact request by WhatsApp.

## Links

- Parent epic [225 Owner communications](225-owner-communications.md)
- [L2-047](../specs/L2.md#l2-047-whatsapp-chat-and-approvals) and [design](../detailed-designs/channels/whatsapp/README.md)

## Acceptance criteria

- [x] L2-047 AC3 — Given `YES <code>` or `NO <code>` from the owner for an open request, when received, then it is approved or declined once.
- [x] L2-047 AC4 — Given an unknown, used or expired code, when received, then nothing runs and the reply says so.
- [x] L2-047 AC5 — Given 5 wrong codes within 10 minutes, when another arrives, then WhatsApp approvals pause for 10 minutes and the UI says so.
- [x] L2-047 AC6 — Given content too long to show in full in one message, when the request is sent, then it asks the owner to decide in the UI and no code is offered.

## Definition of done

- [x] Check requirements and trace coverage.
- [x] Verify journey mapping.
- [x] Check affected Magic Patterns states.
- [x] Check HTML mocks in both themes.
- [x] Verify component and token reuse.
- [x] Review detailed design.
- [x] Demonstrate a failing acceptance test, implement and run npm test.
- [x] Update requirements, issue and epic.

## Notes

The initial fake-sidecar test received only an app link instead of a YES code. DeliveryTests now covers approval, decline, duplicate commands, oversized content, expiry and lockout. WhatsAppInboundTests covers owner and group checks. Live verification is deferred.

The [existing designs](../designs.md), [phone message mocks](../mocks/notifications/phone-message/approval.html), [pause state](../mocks/pages/channels/approvals-paused.html) and shared status banner cover this change. No component or token changes are needed.
