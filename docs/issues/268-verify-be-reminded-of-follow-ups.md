# 268 Verify be reminded of follow-ups journey end to end

**Status:** Completed

**Type:** Slice

**Journey:** Be reminded of follow-ups

**Effort:** 0.25

## Goal

Audit and verify the `Be reminded of follow-ups` journey against its linked L2 acceptance criteria and automated Host test suite.

## Links

- [L2-005](../specs/L2.md#l2-005-what-the-checks-detect)
- [L2-009](../specs/L2.md#l2-009-what-goes-into-the-prompt)
- [L2-023](../specs/L2.md#l2-023-shared-records)

## Acceptance criteria

- [x] L2-005 AC4, L2-009 AC5, L2-023 AC4/5 — Due goal and life-event follow-ups wake the right bot once until rescheduled or closed and include due context in prompts (`FollowUpTests`, `DueContextTests`, `LifeEventTests`).

## Definition of done

- [x] Check requirements and trace coverage.
- [x] Verify journey mapping.
- [x] Check affected Magic Patterns states — N/A: verification slice.
- [x] Check HTML mocks in both themes — N/A: verification slice.
- [x] Verify component and token reuse — N/A: verification slice.
- [x] Review detailed design.
- [x] Run targeted Host tests.
- [x] Update requirements, issue and epic.

## Notes

- Verified `FollowUpTests`, `DueContextTests`, and `LifeEventTests` (included in 71/71 Batch B Host run).
- `L2-005`, `L2-009`, and `L2-023` are `Implemented`.
