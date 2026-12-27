# 085 Build a release package

**Status:** Completed

**Type:** Operations

**Journey:** Install on macOS

**Effort:** 1

## Goal

One command builds a self-contained package per platform with digests.

## Links

- Parent epic [005 — Install on macOS](005-install-on-macos.md).
- Depends on [072](072-keep-secrets-in-the-macos-keychain.md).
- Requirements: [L2](../specs/L2.md) L2-073 AC2, AC3.
- Design: [design: platform/install-and-start](../detailed-designs/platform/install-and-start/README.md).
- Mocks: none named; this item adds no new screen state.

## Files likely to change

- `scripts/package.mjs` (new)
- `scripts/package.test.mjs` (new)

## Acceptance test to write first

- File: `scripts/package.test.mjs`
- Test: `a dry run lists the host, UI, sidecar, model and manifest for each platform`
- Expected failure before the change: there is no script.

## Cases

- Page objects: none; checked at the code or host boundary.
- Success: The package holds a .NET Worker host serving the UI and one sidecar.
- Failure: A missing model file stops with its name.
- Recovery: A second run replaces the output folder.

## Acceptance criteria

- [x] The test above was seen to fail for that reason and now passes.
- [x] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [x] L2-073 AC2: Given the built host, when inspected, then it is a .NET Worker Service that uses hosted services for background work and ASP.NET Core to serve the Angular UI and its API.
- [x] L2-073 AC3: Given any number of bots, when running, then there is one host process and at most one sidecar process.
- [x] `npm ci` and `npm test` pass.
- [x] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
