# 199 Require owner confirmation before trusting imported details

**Status:** Open

**Type:** Slice

**Journey:** Confirm details from untrusted sources

**Effort:** 1

## Goal

Require owner confirmation before trusting imported details.

## Links

- Parent epic [226 Shared information and meetings](226-shared-information-and-meetings.md)
- [L2-009](../specs/L2.md#l2-009-context-assembly) and [design](../detailed-designs/wake-cycle/think/README.md)
- [L2-023](../specs/L2.md#l2-023-contacts-entities-and-life-events) and [design](../detailed-designs/records/shared-records/README.md)
- [L2-002](../specs/L2.md#l2-002-agents-file-and-purpose) and [design](../detailed-designs/bots/manage-bots/README.md)

## Acceptance criteria

- [ ] L2-009 AC6 — Given any included text, message, memory or record carries the untrusted mark, when the step runs, then the wake-up is marked as having held untrusted text.
- [ ] L2-023 AC6 — Given a record written from a wake-up that held untrusted text, when saved, then it carries the untrusted mark until the owner confirms it.
- [ ] L2-002 AC2 — Given a model answer or web content that asks to change the agents file or purpose, when it is processed, then both are unchanged.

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
