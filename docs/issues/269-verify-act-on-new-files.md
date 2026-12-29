# 269 Verify act on new files journey end to end

**Status:** Completed

**Type:** Slice

**Journey:** Act on new files

**Effort:** 0.25

## Goal

Audit and verify the `Act on new files` journey against its linked L2 acceptance criteria and automated Host and Playwright E2E test suites.

## Links

- [L2-005](../specs/L2.md#l2-005-what-the-checks-detect)
- [L2-006](../specs/L2.md#l2-006-event-watchers)

## Acceptance criteria

- [x] L2-005 AC3, L2-006 — Watched folders detect settled new files once and raise wake-ups via folder settings and watchers (`NewFileTests`, `FolderSettingsTests`, `folders.spec.ts`).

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

- Verified `NewFileTests`, `FolderSettingsTests` (included in 71/71 Batch B Host run), and `folders.spec.ts` (1/1).
- `L2-005` and `L2-006` are `Implemented`.
