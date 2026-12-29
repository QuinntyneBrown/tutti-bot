# 270 Verify set research times, folders and limits journey end to end

**Status:** Completed

**Type:** Slice

**Journey:** Set research times, folders and limits

**Effort:** 0.25

## Goal

Audit and verify the `Set research times, folders and limits` journey against its linked L2 acceptance criteria and automated Host and Playwright E2E test suites.

## Links

- [L2-008](../specs/L2.md#l2-008-research-times)
- [L2-011](../specs/L2.md#l2-011-schedules-and-research-times)
- [L2-012](../specs/L2.md#l2-012-limits)

## Acceptance criteria

- [x] L2-008, L2-011, L2-012 — Research times, watched folders, and bot usage limits validate, persist, handle failures, and fit every viewport (`ResearchTimesTests`, `FolderSettingsTests`, `LimitsTests`, `research-times.spec.ts`, `folders.spec.ts`, `limits.spec.ts`).

## Definition of done

- [x] Check requirements and trace coverage.
- [x] Verify journey mapping.
- [x] Check affected Magic Patterns states — N/A: verification slice.
- [x] Check HTML mocks in both themes — N/A: verification slice.
- [x] Verify component and token reuse — N/A: verification slice.
- [x] Review detailed design.
- [x] Run targeted Host and Playwright E2E tests.
- [x] Update requirements, issue and epic.

## Notes

- Verified `ResearchTimesTests`, `FolderSettingsTests`, `LimitsTests` (71/71 Batch B Host run), `research-times.spec.ts` (2/2), `folders.spec.ts` (1/1), and `limits.spec.ts` (2/2).
- `L2-008`, `L2-011`, and `L2-012` are `Implemented`.
