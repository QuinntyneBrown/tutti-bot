# 092 Pause on a rejected token and honour Retry-After

**Status:** Completed

**Type:** Slice

**Journey:** Connect to Tutti

**Effort:** 0.5

## Goal

A 401 pauses sending with a notice, and a 429 waits as told.

## Links

- Parent epic [008 — Connect to Tutti](008-connect-to-tutti.md).
- Depends on [090](090-check-and-keep-the-tutti-token.md).
- Requirements: [L2](../specs/L2.md) L2-027 AC2, AC4.
- Design: [design: engine/send-jobs](../detailed-designs/engine/send-jobs/README.md).
- Mocks: none named; this item adds no new screen state.

## Files likely to change

- `src/TuttiBot.Application/Engine/EngineSender.cs`
- `src/TuttiBot.Application/Engine/EngineConnection.cs`
- `src/TuttiBot.Infrastructure/Engine/TuttiEngineClient.cs`
- `tests/TuttiBot.Host.Tests/EngineLimitsTests.cs` (new)

## Acceptance test to write first

- File: `tests/TuttiBot.Host.Tests/EngineLimitsTests.cs`
- Test: `After_401_nothing_more_is_sent_until_a_new_token`
- Expected failure before the change: sending retries.

## Cases

- Page objects: none; checked at the code or host boundary.
- Success: A 429 with `Retry-After: 30` waits 30 s on the fake clock.
- Failure: A 401 on any call pauses and tells the owner once.
- Recovery: A new token resumes and sends the kept requests once.

## Acceptance criteria

- [x] The test above was seen to fail for that reason and now passes.
- [x] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [x] L2-027 AC2: Given a `401`, when any call gets it, then sending pauses, the owner is told to create a new token and no retry loop runs.
- [x] L2-027 AC4: Given a `429`, when received, then the host waits for `Retry-After`.
- [x] `npm ci` and `npm test` pass (run where IPv6 is absent, so the two IPv6 cases of `StartFailureTests` could not run).
- [x] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
