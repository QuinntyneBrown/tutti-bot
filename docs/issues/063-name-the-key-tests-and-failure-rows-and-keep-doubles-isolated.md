# 063 Name the key tests and failure rows and keep doubles isolated

**Status:** Completed

**Type:** Operations

**Journey:** Ask a bot for work

**Effort:** 0.5

## Goal

`npm test` can select the six architecture tests and six failure rows, and proves it reaches nothing outside loopback.

## Links

- Parent epic [001 — Ask a bot for work](001-ask-a-bot-for-work.md).
- Requirements: [L2](../specs/L2.md) L2-071 AC2, AC3, AC4; L2-072 AC1, AC4.
- Design: [design: platform/verification](../detailed-designs/platform/verification/README.md), [design: testing](../detailed-designs/testing.md).
- Mocks: none named; this item adds no new screen state.

## Files likely to change

- `tests/TuttiBot.Testing/KeyTestAttribute.cs` (new)
- `tests/TuttiBot.Testing/FailureRowAttribute.cs` (new)
- `tests/TuttiBot.Architecture.Tests/TraceTests.cs` (new)
- `tests/TuttiBot.Architecture.Tests/IsolationTests.cs` (new)

## Acceptance test to write first

- File: `tests/TuttiBot.Architecture.Tests/IsolationTests.cs`
- Test: `No_test_registers_a_service_or_reads_a_real_credential_store`
- Expected failure before the change: the scan does not exist; add it with a planted example that it must report.

## Cases

- Page objects: none; checked at the code or host boundary.
- Success: Two runs at once pass with temporary folders and free ports.
- Failure: A test without `// Traces to: L2-nnn`, or one naming an unknown ID, fails the run.
- Recovery: After a killed run, the next run uses new folders and ports and passes.

## Acceptance criteria

- [x] The test above was seen to fail for that reason and now passes.
- [x] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [x] L2-072 AC1: Given the repository, when `npm ci` and `npm test` run, then host, UI and sidecar tests run beside the repository's existing checks and any failure fails the command.
- [x] L2-072 AC4: Given each acceptance test, when inspected, then it names the L2 requirements it covers.
- [x] L2-071 AC2: Given the test suite, when run, then it uses only temporary databases and folders and free loopback ports, and two runs can run at once.
- [x] L2-071 AC3: Given the test suite, when run with outside network blocked, then it passes, and nothing is sent to a live Tutti, WhatsApp or mail server.
- [x] L2-071 AC4: Given any test, when it runs, then it installs no service and uses no real credential.
- [x] `npm ci` and `npm test` pass (run where IPv6 is absent, so the two IPv6 cases of `StartFailureTests` could not run).
- [x] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
