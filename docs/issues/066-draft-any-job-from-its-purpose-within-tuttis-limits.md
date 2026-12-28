# 066 Draft any job from its purpose within Tutti's limits

**Status:** Completed

**Type:** Slice

**Journey:** Ask a bot for work

**Effort:** 1

## Goal

One factory drafts every job with its key, limits, locality, order and capability.

## Links

- Parent epic [001 — Ask a bot for work](001-ask-a-bot-for-work.md).
- Depends on [062](062-build-the-prompt-from-separate-sections-with-a-budget.md), [065](065-hand-each-ended-job-to-a-handler-for-its-purpose.md).
- Requirements: [L2](../specs/L2.md) L2-010 AC1; L2-028 AC1, AC3, AC4, AC5, AC6, AC8.
- Design: [design: engine/send-jobs](../detailed-designs/engine/send-jobs/README.md), [ADR 0006](../adr/0006-job-creation-without-duplicates.md), [ADR 0021](../adr/0021-choices-the-detailed-designs-make.md).
- Mocks: none named; this item adds no new screen state.

## Files likely to change

- `src/TuttiBot.Application/Engine/JobFactory.cs`
- `src/TuttiBot.Application/Engine/JobSpec.cs` (new)
- `src/TuttiBot.Application/Engine/RequestPlanner.cs` (new)
- `src/TuttiBot.Application/Think/Thinker.cs`
- `src/TuttiBot.Application/Engine/EngineSender.cs`
- `tests/TuttiBot.Application.Tests/JobFactoryTests.cs` (new)

## Acceptance test to write first

- File: `tests/TuttiBot.Application.Tests/JobFactoryTests.cs`
- Test: `A_job_that_depends_on_a_local_job_is_local_and_waits_for_its_results`
- Expected failure before the change: the factory drafts thinking jobs only.

## Cases

- Page objects: none; checked at the code or host boundary.
- Success: A planned second job names the first in `dependsOn`, is local, and is written only after the first succeeds, with its result marked as data.
- Failure: A body over 128 KiB or a prompt over budget becomes Refused, is not sent and the owner is told.
- Recovery: A retry after a restart sends the same key and the same bytes.

## Acceptance criteria

- [x] The test above was seen to fail for that reason and now passes.
- [x] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [x] L2-028 AC1: Given any job, thinking, memory and minutes jobs included, when sent, then it was first saved as an engine request with its own ID and exact body, and it has an `Idempotency-Key` derived from that saved request and a `timeLimitSeconds` from 60 to 14,400.
- [x] L2-028 AC3: Given a job whose content can include personal information, when sent, then `localOnly` is true; the host defaults to true.
- [x] L2-028 AC4: Given ordered jobs, when sent, then later ones name earlier ones in `dependsOn`.
- [x] L2-028 AC5: Given a job needs earlier results, when the earlier jobs succeed, then the host includes their results in the next prompt and sends it only then.
- [x] L2-028 AC6: Given a body over 128 KiB or a prompt over the budget, when it is built, then it is shortened or refused before sending, and the owner is told if refused.
- [x] L2-028 AC8: Given a job depends on a local-only job, when built, then it is also local-only.
- [x] L2-010 AC1: Given a wake-up, when a step is requested, then one `custom` job is sent with `output.schema`, `timeLimitSeconds` 300 and `requiredCapabilities` containing `agent:tutti-bot-think`.
- [x] `npm ci` and `npm test` pass (run where IPv6 is absent, so the two IPv6 cases of `StartFailureTests` could not run).
- [x] The change is UTF-8 text, tests included, with no binary file. It is 35 KiB: it was committed directly, so the 24 KiB limit for patches passed between jobs was not needed.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
