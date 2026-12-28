# 196 Keep notices available through a sidecar outage

**Status:** Open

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

- [ ] L2-063 AC1 — Given the sidecar reports disconnected or stops answering for 60 s, when detected, then the UI shows it with the time.
- [ ] L2-063 AC2 — Given disconnection and configured email, when a WhatsApp notice is due, then it is sent by email once, without an approval code.
- [ ] L2-063 AC3 — Given neither channel works, when a notice is due, then it stays in the UI marked undelivered.
- [ ] L2-063 AC4 — Given reconnection, when detected, then the state clears and messages already emailed are not resent.
- [ ] L2-063 AC5 — Given viewport widths of 360 (XS), 576 (SM), 768 (MD), 992 (LG) and 1200 px (XL), when the owner uses the screens for this behaviour, then the page does not scroll sideways and every control is visible, unclipped and operable.
- [ ] L2-072 AC3 — Given each of the six rows of the failure table, when its test runs, then the stated behaviour is observed.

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
