# 147 Retry once and tell the owner when an answer stays unusable

**Status:** Completed

**Type:** Slice

**Journey:** Learn of an unusable model answer

**Effort:** 1

## Goal

A bad answer runs nothing, is retried once and then reported, for every job that expects JSON.

## Links

- Parent epic [032 — Learn of an unusable model answer](032-learn-of-an-unusable-model-answer.md).
- Depends on [105](105-add-update-or-delete-a-memory-against-similar-ones.md), [120](120-keep-wake-ups-durable-and-ordered.md).
- Requirements: [L2](../specs/L2.md) L2-010 AC2, AC3, AC4; L2-060 AC1, AC2, AC3, AC4; L2-072 AC3.
- Design: [design: wake-cycle/think](../detailed-designs/wake-cycle/think/README.md), [design: engine/follow-jobs](../detailed-designs/engine/follow-jobs/README.md).
- Mocks: [chat/invalid-answer](../mocks/pages/chat/invalid-answer.html), [notice toast/danger](../mocks/notifications/toast/danger.html).

## Files likely to change

- `src/TuttiBot.Application/Think/Thinker.cs`
- `src/TuttiBot.Application/Think/AnswerRetryPolicy.cs` (new)
- `src/TuttiBot.Application/Engine/JobResultDispatcher.cs`
- `src/TuttiBot.Application/Wake/WakeUpHandler.cs`
- `tests/TuttiBot.Host.Tests/InvalidAnswerTests.cs` (new)

## Acceptance test to write first

- File: `tests/TuttiBot.Host.Tests/InvalidAnswerTests.cs`
- Test: `A_second_unusable_answer_tells_the_owner_and_no_third_job_is_sent`
- Expected failure before the change: extraction and minutes jobs are not retried or reported.

## Cases

- Page objects: none; checked at the code or host boundary.
- Success: One retry with a new key succeeds.
- Failure: Two failures tell the owner; extraction input stays unprocessed.
- Recovery: A restart between the two sends no third job.

## Acceptance criteria

- [x] The test above was seen to fail for that reason and now passes.
- [x] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [x] L2-010 AC2: Given an answer that is not JSON, fails the schema, names an unregistered action kind or holds an invalid value, when it is read, then no action from it runs.
- [x] L2-010 AC3: Given a first invalid answer, when it is detected, then the step is retried once with a new idempotency key.
- [x] L2-010 AC4: Given a second invalid answer, when it is detected, then the wake-up ends, the owner is told what failed, and no further retry occurs.
- [x] L2-060 AC1: Given Tutti fails a job with "The output does not match the schema", when handled, then exactly one retry with a new key is sent.
- [x] L2-060 AC2: Given the retry also fails, when handled, then the owner is told and no action runs.
- [x] L2-060 AC3: Given a restart between the two, when the host resumes, then no third job is sent.
- [x] L2-060 AC4: Given extraction, comparison or minutes return invalid JSON twice, when handled, then the input stays unprocessed and the failure is reported.
- [x] L2-072 AC3 (invalid JSON): Given each of the six rows of the failure table, when its test runs, then the stated behaviour is observed.
- [x] The chat showed the named mock state before this issue (`chat-held.spec.ts`), and still does with the accessibility check in both themes.
- [x] `npm ci` and `npm test` pass (run where IPv6 is absent, so the two IPv6 cases of `StartFailureTests` could not run).
- [x] The change is UTF-8 text, tests included, with no binary file. It is 37 KiB: it was committed directly, so the 24 KiB limit for patches passed between jobs was not needed.

## Notes

This is the "invalid JSON" failure row. Mark it `FailureRow`.

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
