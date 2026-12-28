# 079 Answer "How's it going?" from saved state

**Status:** Completed

**Type:** Slice

**Journey:** Check how work is going

**Effort:** 1

## Goal

The host answers a progress question from saved jobs and actions, with no model call.

## Links

- Parent epic [003 — Check how work is going](003-check-how-work-is-going.md).
- Depends on [070](070-say-why-no-reply-will-follow.md), [074](074-decide-run-or-ask-by-policy-and-keep-action-states.md).
- Requirements: [L2](../specs/L2.md) L2-012 AC3; L2-014 AC1, AC3, AC4.
- Design: [design: chat/chat-with-a-bot](../detailed-designs/chat/chat-with-a-bot/README.md).
- Mocks: [chat/how-is-it-going](../mocks/pages/chat/how-is-it-going.html), [chat/progress-stopped](../mocks/pages/chat/progress-stopped.html).

## Files likely to change

- `src/TuttiBot.Application/Chat/ProgressQuestion.cs` (new)
- `src/TuttiBot.Application/Chat/ProgressReport.cs` (new)
- `src/TuttiBot.Application/Chat/ReceiveMessage.cs`
- `src/TuttiBot.Application/Chat/ChatModule.cs`
- `src/TuttiBot.Host/Features/Chat/ProgressEndpoints.cs` (new)
- `tests/TuttiBot.Application.Tests/ProgressQuestionTests.cs` (new)
- `tests/TuttiBot.Host.Tests/ProgressTests.cs` (new)

## Acceptance test to write first

- File: `tests/TuttiBot.Host.Tests/ProgressTests.cs`
- Test: `Hows_it_going_lists_each_job_and_its_state_without_a_model_call`
- Expected failure before the change: the question is sent to the model as a normal message.

## Cases

- Page objects: none; checked at the code or host boundary.
- Success: Every spelling lists queued, running, waiting for approval, done and failed with Tutti's waiting reason.
- Failure: With Tutti stopped the answer gives the saved states and the time they were read; at the daily limit it still answers.
- Recovery: After Tutti returns the next answer shows current states.

## Acceptance criteria

- [x] The test above was seen to fail for that reason and now passes.
- [x] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [x] L2-014 AC1: Given jobs that are queued, running, waiting for approval, done and failed, when the owner asks how it is going, then the answer lists each with its state and Tutti's waiting reason where present.
- [x] L2-014 AC3: Given Tutti is stopped, when the owner asks, then the answer gives the last saved states with the time they were read.
- [x] L2-014 AC4: Given the owner types "How's it going?" (any case, with or without punctuation or the apostrophe) or uses the progress button, when received, then the host answers with no model call.
- [x] L2-012 AC3: Given a bot at its limit, when the owner asks "How's it going?", then the host still answers from saved state.
- [x] The screen matches the named mock states and passes the accessibility check in both themes.
- [x] `npm ci` and `npm test` pass (run where IPv6 is absent, so the two IPv6 cases of `StartFailureTests` could not run).
- [x] The change is UTF-8 text, tests included, with no binary file. It is 81 KiB: it was committed directly, so the 24 KiB limit for patches passed between jobs was not needed.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
