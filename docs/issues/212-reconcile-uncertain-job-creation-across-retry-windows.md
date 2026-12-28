# 212 Reconcile uncertain job creation across retry windows

**Status:** Open

**Type:** Slice

**Journey:** Resolve an uncertain job send

**Effort:** 2

## Goal

Reconcile uncertain job creation across retry windows.

## Links

- Parent epic [229 Recovery and lifecycle](229-recovery-and-lifecycle.md)
- [L2-029](../specs/L2.md#l2-029-create-each-job-once) and [design](../detailed-designs/engine/send-jobs/README.md)

## Acceptance criteria

- [ ] L2-029 AC1 — Given the reply to a create is lost, when the host retries within 24 hours, then it sends the same key and body and records the one job ID.
- [ ] L2-029 AC2 — Given an unknown send older than the key period, when the host retries, then it first searches its jobs for the engine request ID and adopts a match.
- [ ] L2-029 AC3 — Given the job list cannot be read, when a retry is due, then nothing is sent.
- [ ] L2-029 AC4 — Given an unknown send older than 7 days with no match, when a retry is due, then the owner is asked first.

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
