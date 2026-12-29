# 274 Verify hear about a stalled job journey end to end

**Status:** Completed

**Type:** Slice

**Journey:** Hear about a stalled job

**Effort:** 0.25

## Goal

Audit and verify the `Hear about a stalled job` journey against its linked L2 acceptance criteria and automated Host test suite.

## Links

- [L2-005](../specs/L2.md#l2-005-what-the-checks-detect)

## Acceptance criteria

- [x] L2-005 AC2 — Silent running jobs and long-queued jobs trigger one stalled wake-up carrying Tutti's reason when present (`StalledJobTests`, `FollowStreamTests`).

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

- Verified `StalledJobTests` and `FollowStreamTests` (56/56 Batch C Host run).
- `L2-005` is `Implemented`.
