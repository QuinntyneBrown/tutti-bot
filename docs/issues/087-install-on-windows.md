# 087 Install on Windows

**Status:** Open

**Type:** Operations

**Journey:** Install on Windows

**Effort:** 1

## Goal

A PowerShell script installs a sign-in task for the current user, with a dry run.

## Links

- Parent epic [006 — Install on Windows](006-install-on-windows.md).
- Depends on [073](073-keep-secrets-in-windows-credential-manager.md), [085](085-build-a-release-package.md).
- Requirements: [L2](../specs/L2.md) L2-055 AC1, AC2, AC3; L2-057 AC1.
- Design: [design: platform/install-and-start](../detailed-designs/platform/install-and-start/README.md).
- Mocks: none named; this item adds no new screen state.

## Files likely to change

- `installer/windows/install.ps1` (new)
- `scripts/install-windows.test.mjs` (new)

## Acceptance test to write first

- File: `scripts/install-windows.test.mjs`
- Test: `a dry run lists every file and task and changes nothing`
- Expected failure before the change: there is no installer.

## Cases

- Page objects: none; checked at the code or host boundary.
- Success: With temporary folders and a fake scheduler the task runs unelevated.
- Failure: Missing Tutti or Node stops before any change.
- Recovery: Running it again leaves one task.

## Acceptance criteria

- [ ] The test above was seen to fail for that reason and now passes.
- [ ] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [ ] L2-055 AC1: Given a dry run, when the installer runs, then it lists every file, task and setting it would create and changes nothing.
- [ ] L2-055 AC2: Given a temporary install folder and a faked task scheduler, when installed, then the task runs at sign-in as the current user without elevation.
- [ ] L2-055 AC3: Given a missing prerequisite (Tutti or a supported Node), when installing, then it stops and names it before changing anything.
- [ ] L2-057 AC1: Given the computer rebooted and nobody has signed in, when observed, then no bot runs.
- [ ] `npm ci` and `npm test` pass.
- [ ] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

The test runs with `pwsh` where present and says so when it is not; the owner has not run it on Windows.

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
