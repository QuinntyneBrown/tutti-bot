# 244 Add uncertain job send reconciliation and owner resolution endpoints

**Status:** Completed

**Type:** Slice

**Journey:** Resolve an uncertain job send

**Effort:** 0.5

## Goal

Give the owner explicit endpoints to resend or abandon an `Unknown` engine request (after 7 days with no match), and verify all four retry-window rules of `L2-029`.

## Links

- [L2-029](../specs/L2.md#l2-029-create-each-job-once)
- [send-jobs design](../detailed-designs/engine/send-jobs/README.md)

## Acceptance criteria

- [x] L2-029 AC1 — Given the reply to a create is lost, when the host retries within 24 hours, then it sends the same key and body and records the one job ID.
- [x] L2-029 AC2 — Given an unknown send older than the key period, when the host retries, then it first searches its jobs for the engine request ID and adopts a match.
- [x] L2-029 AC3 — Given the job list cannot be read, when a retry is due, then nothing is sent.
- [x] L2-029 AC4 — Given an unknown send older than 7 days with no match, when the owner chooses `resend` or `abandon`, then a single fresh request is queued or the old request is cancelled without sending.

## Definition of done

- [x] Check requirements and trace coverage.
- [x] Verify journey mapping.
- [ ] Check affected Magic Patterns states — N/A: backend endpoints (UI in #245).
- [ ] Check HTML mocks in both themes — N/A: no UI change in this slice.
- [ ] Verify component and token reuse — N/A: no UI change in this slice.
- [x] Review detailed design.
- [x] Demonstrate a failing acceptance test, implement and run npm test.
- [x] Update requirements, issue and epic.

## Notes

Adds `UncertainSendResolver` and maps `POST /api/work/{id}/resend` and `POST /api/work/{id}/abandon` in `JobEndpoints`.

Verified: `TuttiBot.Architecture.Tests` (39/39), `UncertainSendTests` (4/4).
