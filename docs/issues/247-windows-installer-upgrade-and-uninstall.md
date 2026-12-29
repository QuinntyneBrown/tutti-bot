# 247 Add upgrade and uninstall options to Windows installer

**Status:** Completed

**Type:** Slice

**Journey:** Install on Windows

**Effort:** 0.5

## Goal

Add `-Upgrade`, `-Uninstall`, and `-RemoveData` (all honoring `-DryRun`) to `installer/windows/install.ps1` so upgrading and uninstalling preserve owner data by default and only remove data when requested.

## Links

- [L2-055](../specs/L2.md#l2-055-install-and-start-on-windows)

## Acceptance criteria

- [x] L2-055 AC4 — Given an upgrade (`-Upgrade`), when run, then program files are replaced, data and settings are kept, and the host migrates the database on start.
- [x] L2-055 AC5 — Given uninstall (`-Uninstall`) without `-RemoveData`, when run, then the scheduled task and program files are removed and data remains; with `-RemoveData`, data is also removed.

## Definition of done

- [x] Check requirements and trace coverage.
- [x] Verify journey mapping.
- [x] Check affected Magic Patterns states — N/A: CLI installer script.
- [x] Check HTML mocks in both themes — N/A: CLI installer script.
- [x] Verify component and token reuse — N/A: CLI installer script.
- [x] Review detailed design.
- [x] Demonstrate a failing acceptance test, implement and run tests.
- [x] Update requirements, issue and epic.

## Notes

- Verified `node --test scripts/install-windows.test.mjs`: 5/5 passed (dry run, install/reinstall, prerequisites/hash checks, `-Upgrade`, `-Uninstall` with and without `-RemoveData`).
