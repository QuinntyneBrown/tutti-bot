# 201 Finalize minutes once and extract private participant memories

**Status:** Open

**Type:** Slice

**Journey:** Hold a meeting with bots

**Effort:** 2

## Goal

Finalize minutes once and extract private participant memories.

## Links

- Parent epic [226 Shared information and meetings](226-shared-information-and-meetings.md)
- [L2-025](../specs/L2.md#l2-025-meetings-and-minutes) and [design](../detailed-designs/records/meetings/README.md)
- [L2-060](../specs/L2.md#l2-060-failure-invalid-json-from-the-model) and [design](../detailed-designs/engine/follow-jobs/README.md)

## Acceptance criteria

- [ ] L2-025 AC2 — Given the owner ends the meeting, when processing completes, then exactly one minutes record exists and lists the participants and date.
- [ ] L2-025 AC3 — Given three participants, when processing completes, then each has its own memories extracted from the whole transcript, and deleting one bot's copy leaves the others.
- [ ] L2-025 AC5 — Given a restart during processing, when the host starts, then processing finishes without a second minutes record or duplicate memories.
- [ ] L2-025 AC6 — Given a transcript longer than the prompt budget, when minutes and extraction run, then it is split into ordered parts that each fit, and no part is left out.
- [ ] L2-060 AC4 — Given extraction, comparison or minutes return invalid JSON twice, when handled, then the input stays unprocessed and the failure is reported.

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
