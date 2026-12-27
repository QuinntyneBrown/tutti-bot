# 182 Upgrade keeping data

**Status:** Open

**Type:** Operations

**Journey:** Upgrade Tutti Bot

**Effort:** 1

## Goal

Installing a newer version keeps data and settings and migrates the database.

## Links

- Parent epic [053 — Upgrade Tutti Bot](053-upgrade-tutti-bot.md).
- Depends on [086](086-install-on-macos.md), [087](087-install-on-windows.md).
- Requirements: [L2](../specs/L2.md) L2-055 AC4; L2-056 AC4.
- Design: [design: platform/install-and-start](../detailed-designs/platform/install-and-start/README.md), [design: platform/data-store](../detailed-designs/platform/data-store/README.md).
- Mocks: none named; this item adds no new screen state.

## Files likely to change

- `installer/macos/install.sh`
- `installer/windows/install.ps1`
- `scripts/upgrade.test.mjs` (new)

## Acceptance test to write first

- File: `scripts/upgrade.test.mjs`
- Test: `an upgrade keeps the data folder untouched`
- Expected failure before the change: the scripts do not stop and replace a running install.

## Cases

- Page objects: none; checked at the code or host boundary.
- Success: Program files are replaced and the database migrates at start.
- Failure: A failed migration leaves the old data and stops the start.
- Recovery: Running the upgrade again succeeds.

## Acceptance criteria

- [ ] The test above was seen to fail for that reason and now passes.
- [ ] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [ ] L2-055 AC4: Given an upgrade, when run, then data and settings are kept and the database is migrated.
- [ ] L2-056 AC4 (upgrade): Given an upgrade or uninstall, when run, then data is kept unless the owner asks to remove it.
- [ ] `npm ci` and `npm test` pass.
- [ ] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
