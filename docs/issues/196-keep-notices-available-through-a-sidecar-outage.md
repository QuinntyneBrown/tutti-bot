# 196 Keep notices available through a sidecar outage

**Status:** Completed

**Type:** Slice

**Journey:** Get notices when WhatsApp disconnects

**Effort:** 2

## Goal

Keep notices available through a sidecar outage.

## Links

- Parent epic [225 Owner communications](225-owner-communications.md)
- [L2-063](../specs/L2.md#l2-063-failure-whatsapp-disconnects) and [design](../detailed-designs/channels/route-and-email/README.md)
- [L2-072](../specs/L2.md#l2-072-the-tests-that-matter-most) and [design](../detailed-designs/platform/verification/README.md)

## Acceptance criteria

- [x] L2-063 AC1 — Given the sidecar reports disconnected or stops answering for 60 s, when detected, then the UI shows it with the time.
- [x] L2-063 AC2 — Given disconnection and configured email, when a WhatsApp notice is due, then it is sent by email once, without an approval code.
- [x] L2-063 AC3 — Given neither channel works, when a notice is due, then it stays in the UI marked undelivered.
- [x] L2-063 AC4 — Given reconnection, when detected, then the state clears and messages already emailed are not resent.
- [x] L2-063 AC5 — Given viewport widths of 360 (XS), 576 (SM), 768 (MD), 992 (LG) and 1200 px (XL), when the owner uses the screens for this behaviour, then the page does not scroll sideways and every control is visible, unclipped and operable.
- [x] L2-072 AC3 — Exercise the WhatsApp disconnection row of the failure table. Issue 211 covers indexing recovery.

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

The initial test got Failed instead of Sent on disconnect. DeliveryTests exercises fake SMTP, reconnection and the case without a fallback. SidecarTests checks silence. The [disconnect mock](../mocks/pages/channels/whatsapp-down.html) and [designs](../designs.md) use the existing warning component. The pairing journey verifies accessibility and all five widths. Live delivery remains deferred.
