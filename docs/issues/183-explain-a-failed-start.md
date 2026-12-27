# 183 Explain a failed start

**Status:** Completed

**Type:** Slice

**Journey:** Fix a failed start

**Effort:** 0.5

## Goal

A second host or a taken port exits with a reason the owner can read.

## Links

- Parent epic [054 — Fix a failed start](054-fix-a-failed-start.md).
- Requirements: [L2](../specs/L2.md) L2-057 AC3, AC4; L2-073 AC3.
- Design: [design: platform/install-and-start](../detailed-designs/platform/install-and-start/README.md).
- Mocks: [sign-in/error](../mocks/pages/sign-in/error.html).

## Files likely to change

- `src/TuttiBot.Host/Program.cs`
- `src/TuttiBot.Host/StartupError.cs` (new)
- `tests/TuttiBot.Host.Tests/StartFailureTests.cs` (new)

## Acceptance test to write first

- File: `tests/TuttiBot.Host.Tests/StartFailureTests.cs`
- Test: `A_taken_port_writes_startup_error_json_and_exits_3`
- Expected failure before the change: nothing is written for the owner.

## Cases

- Page objects: none; checked at the code or host boundary.
- Success: `startup-error.json` names the conflict.
- Failure: A second start exits 2 without writing the database.
- Recovery: A later good start removes the file.

## Acceptance criteria

- [x] The test above was seen to fail for that reason and now passes.
- [x] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [x] L2-057 AC3: Given a second start while one host runs, when attempted, then it exits without opening the database for writing.
- [x] L2-057 AC4: Given the chosen port is taken, when the host starts, then it reports the conflict and does not listen elsewhere silently.
- [x] L2-073 AC3: Given any number of bots, when running, then there is one host process and at most one sidecar process.
- [x] The screen matches the named mock states and passes the accessibility check in both themes. N/A — no screen changes: a host that failed to start serves no page.
- [x] `npm ci` and `npm test` pass.
- [x] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
