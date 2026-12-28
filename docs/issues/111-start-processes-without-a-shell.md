# 111 Start processes without a shell

**Status:** Completed

**Type:** Slice

**Journey:** Withstand hostile content

**Effort:** 0.5

## Goal

Every process the product starts gets an argument list, never a shell string.

## Links

- Parent epic [014 — Withstand hostile content](014-withstand-hostile-content.md).
- Depends on [110](110-validate-every-boundary-and-hide-internals-in-errors.md).
- Requirements: [L2](../specs/L2.md) L2-054 AC3; L2-073 AC5.
- Design: [design: actions/contain-untrusted-content](../detailed-designs/actions/contain-untrusted-content/README.md), [design: platform/data-store](../detailed-designs/platform/data-store/README.md).
- Mocks: none named; this item adds no new screen state.

## Files likely to change

- `src/TuttiBot.Infrastructure/Processes/ProcessRunner.cs` (new)
- `src/TuttiBot.Infrastructure/Channels/SidecarProcess.cs`
- `tests/TuttiBot.Architecture.Tests/ShellFreeProcessTests.cs`

## Acceptance test to write first

- File: `tests/TuttiBot.Architecture.Tests/ShellFreeProcessTests.cs`
- Test: `Only_ProcessRunner_starts_a_process_and_uses_no_shell`
- Expected failure before the change: the sidecar starts its process directly.

## Cases

- Page objects: none; checked at the code or host boundary.
- Success: The sidecar starts through `ProcessRunner`; no agent CLI is started by the host.
- Failure: A folder name with shell syntax reaches the process as one argument.
- Recovery: A process that fails to start is reported and retried by its owner.

## Acceptance criteria

- [x] The test above was seen to fail for that reason and now passes.
- [x] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [x] L2-054 AC3: Given the product starts a process, when arguments are passed, then no shell interprets them.
- [x] L2-073 AC5: Given long work, when a bot needs it, then it is a Tutti job and the host runs no agent CLI itself.
- [x] `npm ci` and `npm test` pass (run where IPv6 is absent, so the two IPv6 cases of `StartFailureTests` could not run).
- [x] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
