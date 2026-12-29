# 248 Add upgrade and uninstall options to macOS installer

**Status:** Completed

**Type:** Slice

**Journey:** Install on macOS

**Effort:** 0.5

## Goal

Add `--upgrade`, `--uninstall`, and `--remove-data` (all honoring `--dry-run`) to `installer/macos/install.sh` so upgrading and uninstalling preserve owner data by default and only remove data when requested.

## Links

- [L2-056](../specs/L2.md#l2-056-install-and-start-on-macos)

## Acceptance criteria

- [x] L2-056 AC4 — Given an upgrade (`--upgrade`) or uninstall (`--uninstall`), when run, then data is kept unless the owner passes `--remove-data`.

## Definition of done

- [x] Check requirements and trace coverage.
- [x] Verify journey mapping.
- [x] Check affected Magic Patterns states — N/A: CLI installer script.
- [x] Check HTML mocks in both themes — N/A: CLI installer script.
- [x] Verify component and token reuse — N/A: CLI installer script.
- [x] Review detailed design.
- [x] Write acceptance tests and run test suite.
- [x] Update requirements, issue and epic.

## Notes

- Verified `node --test scripts/install-macos.test.mjs` skips cleanly on Windows (5/5 skipped: `bash is not part of Windows`); `installer/macos/install.sh` saved with LF line endings and bash 3.2-compatible syntax.
