# 189 Uninstall Tutti Bot

**Status:** Open

**Type:** Operations

**Journey:** Uninstall Tutti Bot

**Effort:** 0.5

## Goal

Uninstall removes program and start entry and keeps data unless asked.

## Links

- Parent epic [059 — Uninstall Tutti Bot](059-uninstall-tutti-bot.md).
- Depends on [182](182-upgrade-keeping-data.md).
- Requirements: [L2](../specs/L2.md) L2-055 AC5; L2-056 AC4.
- Design: [design: platform/install-and-start](../detailed-designs/platform/install-and-start/README.md).
- Mocks: none named; this item adds no new screen state.

## Files likely to change

- `installer/macos/install.sh`
- `installer/windows/install.ps1`
- `scripts/uninstall.test.mjs` (new)

## Acceptance test to write first

- File: `scripts/uninstall.test.mjs`
- Test: `uninstall keeps data and the remove option deletes it`
- Expected failure before the change: no uninstall option exists.

## Cases

- Page objects: none; checked at the code or host boundary.
- Success: Task or agent and files are gone, data stays.
- Failure: A dry run changes nothing.
- Recovery: Uninstalling twice succeeds.

## Acceptance criteria

- [ ] The test above was seen to fail for that reason and now passes.
- [ ] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [ ] L2-055 AC5: Given uninstall, when run without the remove-data option, then the task and program files are removed and data remains.
- [ ] L2-056 AC4 (uninstall): Given an upgrade or uninstall, when run, then data is kept unless the owner asks to remove it.
- [ ] `npm ci` and `npm test` pass.
- [ ] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
