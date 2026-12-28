# 194 Decide one exact request by WhatsApp

**Status:** Open

**Type:** Slice

**Journey:** Decide a request on WhatsApp

**Effort:** 2

## Goal

Decide one exact request by WhatsApp.

## Links

- Parent epic [225 Owner communications](225-owner-communications.md)
- [L2-047](../specs/L2.md#l2-047-whatsapp-chat-and-approvals) and [design](../detailed-designs/channels/whatsapp/README.md)

## Acceptance criteria

- [ ] L2-047 AC3 — Given `YES <code>` or `NO <code>` from the owner for an open request, when received, then it is approved or declined once.
- [ ] L2-047 AC4 — Given an unknown, used or expired code, when received, then nothing runs and the reply says so.
- [ ] L2-047 AC5 — Given 5 wrong codes within 10 minutes, when another arrives, then WhatsApp approvals pause for 10 minutes and the UI says so.
- [ ] L2-047 AC6 — Given content too long to show in full in one message, when the request is sent, then it asks the owner to decide in the UI and no code is offered.

## Definition of done

- [ ] Check requirements and trace coverage.
- [ ] Verify journey mapping.
- [ ] Check affected Magic Patterns states.
- [ ] Check HTML mocks in both themes.
- [ ] Verify component and token reuse.
- [ ] Review detailed design.
- [ ] Demonstrate a failing acceptance test, implement and run npm test.
- [ ] Update requirements, issue and epic.

## Notes

Use isolated doubles and synthetic data. Document any inapplicable steps here.
