# 148 Keep step and daily limits across restarts

**Status:** Completed

**Type:** Slice

**Journey:** Reach a usage limit

**Effort:** 1

## Goal

A ninth step and a call over the daily limit send nothing, and held work resumes after midnight.

## Links

- Parent epic [033 — Reach a usage limit](033-reach-a-usage-limit.md).
- Depends on [147](147-retry-once-and-tell-the-owner-when-an-answer-stays-unusable.md).
- Requirements: [L2](../specs/L2.md) L2-011 AC1, AC3; L2-012 AC1, AC2, AC4.
- Design: [design: wake-cycle/think](../detailed-designs/wake-cycle/think/README.md), [design: wake-cycle/run-wake-ups](../detailed-designs/wake-cycle/run-wake-ups/README.md).
- Mocks: [chat/step-limit](../mocks/pages/chat/step-limit.html), [chat/daily-limit](../mocks/pages/chat/daily-limit.html), [notice toast/limit](../mocks/notifications/toast/limit.html).

## Files likely to change

- `src/TuttiBot.Application/Wake/WakeUpHandler.cs`
- `src/TuttiBot.Application/Wake/CallBudget.cs` (new)
- `src/TuttiBot.Infrastructure/Data/SqliteCallCountStore.cs` (new)
- `src/TuttiBot.Host/Background/HeldReleaser.cs` (new)
- `tests/TuttiBot.Host.Tests/LimitTests.cs` (new)

## Acceptance test to write first

- File: `tests/TuttiBot.Host.Tests/LimitTests.cs`
- Test: `Two_jobs_with_one_call_left_send_only_one`
- Expected failure before the change: reservation is not atomic.

## Cases

- Page objects: none; checked at the code or host boundary.
- Success: After local midnight the held wake-up is handled.
- Failure: The owner is told once that day.
- Recovery: A restart after step 3 counts from 3.

## Acceptance criteria

- [x] The test above passes. It was not seen to fail, because the reservation was already atomic. Telling the owner once a day and logging the step limit were seen to fail first.
- [x] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [x] L2-011 AC1: Given a limit of 8, when the model asks for a ninth step, then no ninth job is sent, the wake-up ends and the log records that the step limit was reached.
- [x] L2-011 AC3: Given a restart after step 3, when the wake-up resumes, then the count starts at 3.
- [x] L2-012 AC1: Given a bot at its limit, when a wake-up needs a model, then no job is sent, the wake-up is held and the owner is told once that day.
- [x] L2-012 AC2: Given a held wake-up, when local midnight passes, then the count resets and the wake-up is handled.
- [x] L2-012 AC4: Given two jobs requested at once with one call left, when they are reserved, then only one is sent.
- [x] The chat already showed the named mock states with the accessibility check in both themes (`chat-held.spec.ts`). The limit toast comes with the notices of issue 153.
- [x] `npm ci` and `npm test` pass (run where IPv6 is absent, so the two IPv6 cases of `StartFailureTests` could not run).
- [x] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
