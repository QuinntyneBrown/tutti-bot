# 205 Retain redacted diagnostic events for fourteen days

**Status:** Open

**Type:** Slice

**Journey:** Check Tutti Bot's health

**Effort:** 1

## Goal

Retain redacted diagnostic events for fourteen days.

## Links

- Parent epic [227 Bot operation and diagnostics](227-bot-operation-and-diagnostics.md)
- [L2-075](../specs/L2.md#l2-075-health-and-diagnostic-logs) and [design](../detailed-designs/platform/data-store/README.md)

## Acceptance criteria

- [ ] L2-075 AC2 — Given any log entry, when written, then it has time, level and, where they apply, bot, wake-up, action and job IDs, and no secret, message text or memory text.
- [ ] L2-075 AC3 — Given 14 days, when logs roll, then older diagnostic logs are removed while the action log is kept.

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
