# 083 Accept Tutti's signed callbacks

**Status:** Completed

**Type:** Slice

**Journey:** Get a job's result

**Effort:** 1

## Goal

Tutti can report a local job's end at once over a signed loopback callback.

## Links

- Parent epic [004 — Get a job's result](004-get-a-jobs-result.md).
- Depends on [082](082-wake-the-bot-when-its-job-ends-and-post-the-result-in-the-chat.md).
- Requirements: [L2](../specs/L2.md) L2-006 AC2; L2-028 AC7; L2-031 AC1, AC2, AC3, AC4.
- Design: [design: engine/follow-jobs](../detailed-designs/engine/follow-jobs/README.md), [design: security/sign-in-and-secrets](../detailed-designs/security/sign-in-and-secrets/README.md).
- Mocks: none named; this item adds no new screen state.

## Files likely to change

- `src/TuttiBot.Host/Features/Callbacks/CallbackEndpoints.cs` (new)
- `src/TuttiBot.Host/Features/Callbacks/TuttiSignature.cs` (new)
- `src/TuttiBot.Application/Engine/CallbackSecret.cs` (new)
- `src/TuttiBot.Application/Engine/JobFactory.cs`
- `src/TuttiBot.Application/Engine/EngineSender.cs`
- `src/TuttiBot.Application/Engine/IEngineRequestStore.cs`
- `src/TuttiBot.Infrastructure/Data/SqliteEngineRequestStore.cs`
- `src/TuttiBot.Host/Security/SessionGuard.cs`
- `tests/TuttiBot.Host.Tests/CallbackTests.cs` (new)

## Acceptance test to write first

- File: `tests/TuttiBot.Host.Tests/CallbackTests.cs`
- Test: `A_wrong_or_stale_signature_answers_401_and_changes_nothing`
- Expected failure before the change: the route does not exist and drafts carry no callback.

## Cases

- Page objects: none; checked at the code or host boundary.
- Success: A valid callback is saved, answered 2xx and wakes the bot once, also when the stream reports the same end.
- Failure: A wrong signature or a time over 5 minutes off answers 401; an unknown job creates nothing.
- Recovery: A repeated delivery ID answers 2xx and is handled once, also across a restart.

## Acceptance criteria

- [x] The test above was seen to fail for that reason and now passes.
- [x] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [x] L2-031 AC1: Given a callback with a valid `Tutti-Signature` over the raw body, when received, then it is saved and answered `2xx` within 10 s.
- [x] L2-031 AC2: Given a wrong signature or a time more than 5 minutes from now, when received, then the answer is 401 and nothing changes.
- [x] L2-031 AC3: Given a repeated `Tutti-Delivery`, when received, then it is answered `2xx` and handled once.
- [x] L2-031 AC4: Given a validly signed callback for an unknown job, when received, then nothing is created.
- [x] L2-028 AC7: Given a local-only job, when it is sent, then its draft carries `callback` with a loopback URL and a secret.
- [x] L2-006 AC2: Given the same job ends and is reported by both the event stream and a callback, when both arrive, then one wake-up is created.
- [x] `npm ci` and `npm test` pass (run where IPv6 is absent, so the two IPv6 cases of `StartFailureTests` could not run).
- [x] The change is UTF-8 text, tests included, with no binary file. It is 47 KiB: it was committed directly, so the 24 KiB limit for patches passed between jobs was not needed.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
