# 197 Search contacts and edit or remove a selected contact

**Status:** Open

**Type:** Slice

**Journey:** Keep shared records

**Effort:** 2

## Goal

Search contacts and edit or remove a selected contact.

## Links

- Parent epic [226 Shared information and meetings](226-shared-information-and-meetings.md)
- [L2-023](../specs/L2.md#l2-023-contacts-entities-and-life-events) and [design](../detailed-designs/records/shared-records/README.md)

## Acceptance criteria

- [ ] L2-023 AC3 — Given a record written by a bot, when viewed, then it shows which bot wrote it, when and from which source.
- [ ] L2-023 AC5 — Given a follow-up date on a record, when saved, then it names at least one bot to follow it up, the default bot unless the owner chooses.
- [ ] L2-023 AC6 — Given a record written from a wake-up that held untrusted text, when saved, then it carries the untrusted mark until the owner confirms it.
- [ ] L2-023 AC7 — Given viewport widths of 360 (XS), 576 (SM), 768 (MD), 992 (LG) and 1200 px (XL), when the owner uses the screens for this behaviour, then the page does not scroll sideways and every control is visible, unclipped and operable.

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
