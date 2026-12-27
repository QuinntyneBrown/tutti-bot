# 065 Hand each ended job to a handler for its purpose

**Status:** Completed

**Type:** Slice

**Journey:** Ask a bot for work

**Effort:** 1

## Goal

A result is applied once by the handler of its purpose, so research, photo and memory jobs add their own files.

## Links

- Parent epic [001 — Ask a bot for work](001-ask-a-bot-for-work.md).
- Depends on [061](061-register-action-kinds-and-validate-every-proposal.md).
- Requirements: [L2](../specs/L2.md) L2-028 AC2; L2-030 AC4, AC6.
- Design: [design: engine/follow-jobs](../detailed-designs/engine/follow-jobs/README.md), [design: engine/send-jobs](../detailed-designs/engine/send-jobs/README.md).
- Mocks: none named; this item adds no new screen state.

## Files likely to change

- `src/TuttiBot.Application/Engine/IJobResultHandler.cs` (new)
- `src/TuttiBot.Application/Engine/JobResultDispatcher.cs` (new)
- `src/TuttiBot.Application/Engine/EngineFollower.cs`
- `src/TuttiBot.Application/Engine/EngineModule.cs`
- `src/TuttiBot.Application/Engine/IEngineRequestStore.cs`
- `src/TuttiBot.Infrastructure/Data/SqliteEngineRequestStore.cs`
- `src/TuttiBot.Domain/Engine/RequestPurpose.cs`
- `tests/TuttiBot.Host.Tests/JobResultTests.cs` (new)

## Acceptance test to write first

- File: `tests/TuttiBot.Host.Tests/JobResultTests.cs`
- Test: `A_job_that_ended_while_the_host_was_stopped_is_handled_once`
- Expected failure before the change: no `handled_at` is written and no handler is dispatched.

## Cases

- Page objects: none; checked at the code or host boundary.
- Success: A succeeded job is read, its output validated in the host and handled exactly once, with its handled time saved.
- Failure: Output that fails the schema counts as a failure even when Tutti says Succeeded.
- Recovery: A stop between the result and the handling handles it after restart, without a second effect.

## Acceptance criteria

- [x] The test above was seen to fail for that reason and now passes.
- [x] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [x] L2-030 AC4: Given a job that ended while the host was stopped, when the host starts, then its status and result are read and handled once.
- [x] L2-030 AC6: Given the stream sends `reset`, when the history replays, then no result is handled twice and no saved state moves backwards.
- [x] L2-028 AC2: Given a job that needs structured results, when sent, then it has `output.schema` and the host also validates the result.
- [x] `npm ci` and `npm test` pass.
- [x] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
