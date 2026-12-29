# 233 Normalize CRLF line endings in detailed-design checker

**Status:** Completed

**Type:** Slice

**Journey:** Fix a failed start

**Effort:** 0.1

## Goal

Ensure `npm run check:designs` and Windows link-based host tests pass cleanly on Windows checkouts without altering documentation content or bypassing OS privileges.

## Links

- [L2-072](../specs/L2.md#l2-072-the-tests-that-matter-most)
- [check-detailed-designs.mjs](../../scripts/check-detailed-designs.mjs)
- [TestLinks.cs](../../tests/TuttiBot.Testing/TestLinks.cs)

## Acceptance criteria

- [x] `npm run check:designs` normalizes `\r\n` to `\n` before parsing `docs/specs/L2.md`, design READMEs, and `tests.md`.
- [x] `npm run check:designs` exits `0` on Windows and reports all 75 requirements.
- [x] Host link tests (`FolderSettingsTests`, `EmailSendTests`, `NewFileTests`) pass on Windows without Developer Mode by falling back to standard NTFS directory junctions (`TestLinks`) and cleaning reparse points non-recursively in `TempFolder.Dispose()`.
- [x] `EmailSendTests.State` filters to `kind = 'email.send'` to avoid concurrent action races.

## Definition of done

- [x] Check requirements and trace coverage.
- [x] Verify journey mapping.
- [x] Check affected Magic Patterns states — N/A: build verification script and test fixtures only.
- [x] Check HTML mocks in both themes — N/A: build verification script and test fixtures only.
- [x] Verify component and token reuse — N/A: build verification script and test fixtures only.
- [x] Review detailed design — N/A: existing script and test fixture fixes.
- [x] Demonstrate a failing acceptance test, implement and run npm test.
- [x] Update requirements, issue and epic.

## Notes

On Windows with CRLF line endings, `scripts/check-detailed-designs.mjs` split `docs/specs/L2.md` on `\n\n` and `\n(?=## L2-)` without normalizing `\r\n`, causing all 75 requirements to report false diffs. In addition, Windows hosts without symlink privilege (`ERROR_PRIVILEGE_NOT_HELD`) threw `IOException` in three host tests; `TestLinks` provides an NTFS junction fallback and `TempFolder.Dispose()` removes reparse points non-recursively before recursive deletion.

Verified: `npm run check:designs` (75 requirements, 363 scenarios, 132 diagrams), `FolderSettingsTests`, `EmailSendTests`, `NewFileTests` (15/15 passed), and `npx playwright test` (192/192 passed).
