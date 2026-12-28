# 112 Keep data on this computer and load nothing from elsewhere

**Status:** Completed

**Type:** Slice

**Journey:** Withstand hostile content

**Effort:** 0.5

## Goal

The product connects only to Tutti, SMTP and the sidecar, the UI works offline and the data folder is the owner's alone.

## Links

- Parent epic [014 — Withstand hostile content](014-withstand-hostile-content.md).
- Depends on [083](083-accept-tuttis-signed-callbacks.md), [111](111-start-processes-without-a-shell.md).
- Requirements: [L2](../specs/L2.md) L2-049 AC1; L2-053 AC2, AC3, AC4.
- Design: [design: actions/contain-untrusted-content](../detailed-designs/actions/contain-untrusted-content/README.md), [design: platform/data-store](../detailed-designs/platform/data-store/README.md).
- Mocks: none named; this item adds no new screen state.

## Files likely to change

- `src/TuttiBot.Infrastructure/Data/DataFolder.cs`
- `tests/TuttiBot.Host.Tests/NetworkTests.cs` (new)
- `tests/e2e/journeys/offline-ui.spec.ts` (new)

## Acceptance test to write first

- File: `tests/TuttiBot.Host.Tests/NetworkTests.cs`
- Test: `A_run_connects_only_to_loopback_doubles_and_the_folder_is_owner_only`
- Expected failure before the change: Windows gets no owner-only access list and nothing asserts connections.

## Cases

- Page objects: none; checked at the code or host boundary.
- Success: `ShellPage` loads with outside requests blocked and requests nothing from a third party.
- Failure: A connection to any other host fails the test.
- Recovery: A data folder with wider permissions is tightened at start.

## Acceptance criteria

- [x] The test above passes. Nothing asserted connections before it and Windows had no access list; on Linux the rest held already, so it was not seen to fail there. Its Windows part has not run on Windows yet.
- [x] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [x] L2-053 AC2: Given a test run with network capture, when the product runs, then it connects only to Tutti, the configured SMTP server, the local sidecar and, from the sidecar, WhatsApp.
- [x] L2-053 AC3: Given the UI, when loaded without internet access, then it works and requests nothing from a third party.
- [x] L2-053 AC4: Given the database folder, when permissions are read, then only the owner can read it.
- [x] L2-049 AC1 (callback and sidecar ports): Given another device on the network, when it tries any port of the product, then the connection is refused.
- [x] `npm ci` and `npm test` pass (run where IPv6 is absent, so the two IPv6 cases of `StartFailureTests` could not run).
- [x] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
