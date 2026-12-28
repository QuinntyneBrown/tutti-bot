# 084 Follow job status live

**Status:** Completed

**Type:** Slice

**Journey:** Get a job's result

**Effort:** 1

## Goal

Saved job state and the UI change within 2 s, over at most 20 streams that resume without gaps.

## Links

- Parent epic [004 — Get a job's result](004-get-a-jobs-result.md).
- Depends on [083](083-accept-tuttis-signed-callbacks.md).
- Requirements: [L2](../specs/L2.md) L2-028 AC7; L2-030 AC1, AC2, AC3.
- Design: [design: engine/follow-jobs](../detailed-designs/engine/follow-jobs/README.md).
- Mocks: none named; this item adds no new screen state.

## Files likely to change

- `src/TuttiBot.Application/Engine/EngineFollower.cs`
- `src/TuttiBot.Application/Engine/JobStreamSet.cs` (new)
- `src/TuttiBot.Infrastructure/Engine/TuttiEngineClient.cs`
- `src/TuttiBot.Infrastructure/Data/SqliteEngineRequestStore.cs`
- `tests/TuttiBot.Host.Tests/FollowStreamTests.cs` (new)

## Acceptance test to write first

- File: `tests/TuttiBot.Host.Tests/FollowStreamTests.cs`
- Test: `A_dropped_stream_resumes_from_the_last_event_id`
- Expected failure before the change: the follower only polls.

## Cases

- Page objects: none; checked at the code or host boundary.
- Success: A status change is saved within 2 s.
- Failure: With 25 jobs, 20 stream and 5 are polled at least every 30 s.
- Recovery: After a reconnect no status is missed or applied twice.

## Acceptance criteria

- [x] The test above was seen to fail for that reason and now passes.
- [x] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [x] L2-030 AC1: Given a sent job, when its status changes, then the saved state and the UI change within 2 s.
- [x] L2-030 AC2: Given a dropped event stream, when it reconnects with `Last-Event-ID`, then no status is missed or applied twice.
- [x] L2-030 AC3: Given more than 20 unfinished jobs, when followed, then at most 20 streams are open and the rest are read by polling at least every 30 s.
- [x] L2-028 AC7 (stream fallback): Given a local-only job, when it is sent, then its draft carries `callback` with a loopback URL and a secret.
- [x] `npm ci` and `npm test` pass (run where IPv6 is absent, so the two IPv6 cases of `StartFailureTests` could not run).
- [x] The change is UTF-8 text, tests included, with no binary file. It is 40 KiB: it was committed directly, so the 24 KiB limit for patches passed between jobs was not needed.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
