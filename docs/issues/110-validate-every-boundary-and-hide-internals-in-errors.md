# 110 Validate every boundary and hide internals in errors

**Status:** Completed

**Type:** Slice

**Journey:** Withstand hostile content

**Effort:** 1

## Goal

Oversized or odd input is refused with a reason, treated as data, and errors leak nothing.

## Links

- Parent epic [014 — Withstand hostile content](014-withstand-hostile-content.md).
- Depends on [109](109-ask-before-research-that-follows-outside-text.md).
- Requirements: [L2](../specs/L2.md) L2-054 AC1, AC2, AC4.
- Design: [design: actions/contain-untrusted-content](../detailed-designs/actions/contain-untrusted-content/README.md).
- Mocks: none named; this item adds no new screen state.

## Files likely to change

- `src/TuttiBot.Application/Validation/InputLimits.cs` (new)
- `src/TuttiBot.Host/Security/RefusedValues.cs`
- `src/TuttiBot.Host/Security/BodyLimits.cs` (new)
- `src/TuttiBot.Host/TuttiBotHost.cs`
- `tests/TuttiBot.Host.Tests/InputBoundaryTests.cs` (new)
- `tests/TuttiBot.Architecture.Tests/ShellFreeProcessTests.cs` (new)

## Acceptance test to write first

- File: `tests/TuttiBot.Host.Tests/InputBoundaryTests.cs`
- Test: `A_body_over_64_KiB_is_refused_and_nothing_is_stored`
- Expected failure before the change: UI routes accept 256 KiB.

## Cases

- Page objects: none; checked at the code or host boundary.
- Success: Path, SQL, shell and markup text is stored and shown unchanged as data.
- Failure: A malformed or oversized body answers a problem with a reason and no stack trace, secret or prompt.
- Recovery: The next valid request succeeds.

## Acceptance criteria

- [x] The test above was seen to fail for that reason and now passes.
- [x] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [x] L2-054 AC1: Given an oversized or malformed request body, when received, then it is refused with a reason and nothing is stored.
- [x] L2-054 AC2: Given file names, message text or model output containing path, SQL, shell or markup syntax, when used, then they are handled as data.
- [x] L2-054 AC4: Given an error response, when returned, then it holds no stack trace, secret or prompt.
- [x] `npm ci` and `npm test` pass (run where IPv6 is absent, so the two IPv6 cases of `StartFailureTests` could not run).
- [x] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
