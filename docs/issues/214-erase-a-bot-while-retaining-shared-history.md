# 214 Erase a bot while retaining shared history

**Status:** Open

**Type:** Slice

**Journey:** Delete a bot

**Effort:** 3

## Goal

Erase a bot while retaining shared history.

## Links

- Parent epic [229 Recovery and lifecycle](229-recovery-and-lifecycle.md)
- [L2-001](../specs/L2.md#l2-001-create-and-manage-bots) and [design](../detailed-designs/bots/manage-bots/README.md)
- [L2-025](../specs/L2.md#l2-025-meetings-and-minutes) and [design](../detailed-designs/records/meetings/README.md)
- [L2-040](../specs/L2.md#l2-040-action-log) and [design](../detailed-designs/actions/gate-and-approve/README.md)
- [L2-074](../specs/L2.md#l2-074-local-data-store) and [design](../detailed-designs/platform/data-store/README.md)

## Acceptance criteria

- [ ] L2-001 AC4 — Given a bot, when the owner confirms its deletion, then its private data is erased, its unfinished jobs are cancelled, its open approvals are declined, and shared records and redacted action log entries remain.
- [ ] L2-025 AC3 — Given three participants, when processing completes, then each has its own memories extracted from the whole transcript, and deleting one bot's copy leaves the others.
- [ ] L2-040 AC5 — Given a bot is deleted, when the log is read, then its entries keep kind, times, policy result and outcome, with content and reason redacted.
- [ ] L2-074 AC4 — Given private data types, when the schema is checked, then each row carries its bot ID; shared types carry their writer.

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
