# 086 Install on macOS

**Status:** Completed

**Type:** Operations

**Journey:** Install on macOS

**Effort:** 1

## Goal

A script installs a LaunchAgent for the current user, with a dry run.

## Links

- Parent epic [005 — Install on macOS](005-install-on-macos.md).
- Depends on [085](085-build-a-release-package.md).
- Requirements: [L2](../specs/L2.md) L2-056 AC1, AC2, AC3; L2-057 AC1.
- Design: [design: platform/install-and-start](../detailed-designs/platform/install-and-start/README.md).
- Mocks: none named; this item adds no new screen state.

## Files likely to change

- `installer/macos/install.sh` (new)
- `installer/macos/to.tuttibot.host.plist` (new)
- `scripts/install-macos.test.mjs` (new)

## Acceptance test to write first

- File: `scripts/install-macos.test.mjs`
- Test: `a dry run lists every file and changes nothing`
- Expected failure before the change: there is no installer.

## Cases

- Page objects: none; checked at the code or host boundary.
- Success: With temporary folders and a fake `launchctl` the agent runs at sign-in without `sudo`.
- Failure: Missing Tutti or Node stops before any change.
- Recovery: Running it again leaves one agent.

## Acceptance criteria

- [x] The test above was seen to fail for that reason and now passes.
- [x] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [x] L2-056 AC1: Given a dry run, when the installer runs, then it lists every file, agent and setting and changes nothing.
- [x] L2-056 AC2: Given temporary folders and a faked `launchctl`, when installed, then the LaunchAgent starts the host at sign-in as the current user without `sudo`.
- [x] L2-056 AC3: Given a missing prerequisite, when installing, then it stops and names it before changing anything.
- [x] L2-057 AC1: Given the computer rebooted and nobody has signed in, when observed, then no bot runs.
- [x] `npm ci` and `npm test` pass (run where IPv6 is absent, so the two IPv6 cases of `StartFailureTests` could not run).
- [x] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

Never call the real `launchctl`.

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
