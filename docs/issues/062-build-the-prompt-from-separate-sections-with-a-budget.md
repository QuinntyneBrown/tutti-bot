# 062 Build the prompt from separate sections with a budget

**Status:** Completed

**Type:** Slice

**Journey:** Ask a bot for work

**Effort:** 1

## Goal

The prompt is assembled from one class for each part, trimmed by priority, with untrusted text fenced and no secret.

## Links

- Parent epic [001 — Ask a bot for work](001-ask-a-bot-for-work.md).
- Requirements: [L2](../specs/L2.md) L2-002 AC3; L2-009 AC1, AC2, AC3, AC4, AC6.
- Design: [design: wake-cycle/think](../detailed-designs/wake-cycle/think/README.md), [ADR 0015](../adr/0015-untrusted-content-and-restricted-profiles.md), [ADR 0017](../adr/0017-research-limits.md).
- Mocks: none named; this item adds no new screen state.

## Files likely to change

- `src/TuttiBot.Application/Think/ContextBuilder.cs`
- `src/TuttiBot.Application/Think/IPromptSection.cs` (new)
- `src/TuttiBot.Application/Think/PromptPart.cs` (new)
- `src/TuttiBot.Application/Think/PromptBudget.cs` (new)
- `src/TuttiBot.Application/Think/SecretGuard.cs` (new)
- `src/TuttiBot.Application/Think/OwnerSection.cs` (new)
- `src/TuttiBot.Application/Think/RecentMessagesSection.cs` (new)
- `src/TuttiBot.Application/Think/BotSection.cs` (new)
- `src/TuttiBot.Application/Think/ThinkModule.cs`
- `src/TuttiBot.Application/Wake/WakeUpHandler.cs`
- `tests/TuttiBot.Application.Tests/PromptBudgetTests.cs` (new)
- `tests/TuttiBot.Application.Tests/ContextBuilderTests.cs`

## Acceptance test to write first

- File: `tests/TuttiBot.Application.Tests/PromptBudgetTests.cs`
- Test: `A_prompt_that_holds_a_stored_secret_is_refused`
- Expected failure before the change: no guard exists, so the secret is sent.

## Cases

- Page objects: none; checked at the code or host boundary.
- Success: A wake-up with untrusted history is fenced, labelled with its source and marked as having held untrusted text.
- Failure: Over 24,000 characters, older messages go first and the purpose, current message and security lines stay.
- Recovery: When the fixed parts alone exceed the budget, the step is refused and the owner is told; a later shorter message is answered.

## Acceptance criteria

- [x] The test above was seen to fail for that reason and now passes.
- [x] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [x] L2-009 AC1: Given a wake-up, when the prompt is built, then it holds those parts for that bot and no other bot's private data.
- [x] L2-009 AC2: Given parts longer than the budget of 24,000 characters, when the prompt is built, then older messages, older state and lower-ranked memories are left out first and the agents file, purpose, the owner's current message and security instructions remain.
- [x] L2-009 AC3: Given web, file or third-party text, when it is included, then it is delimited and labelled with its source, and text inside it that imitates the delimiters is escaped.
- [x] L2-009 AC4: Given any prompt, when it is inspected, then it holds no token, password or secret.
- [x] L2-009 AC6: Given any included text, message, memory or record carries the untrusted mark, when the step runs, then the wake-up is marked as having held untrusted text.
- [x] L2-002 AC3: Given two bots, when a prompt is built for one, then it holds nothing from the other's agents file or purpose.
- [x] `npm ci` and `npm test` pass.
- [x] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
