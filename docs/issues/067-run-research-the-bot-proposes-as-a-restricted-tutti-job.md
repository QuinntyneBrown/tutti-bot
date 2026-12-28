# 067 Run research the bot proposes as a restricted Tutti job

**Status:** Completed

**Type:** Slice

**Journey:** Ask a bot for work

**Effort:** 1

## Goal

"Find a synthetic price" makes the bot start a research job whose result is saved as web data.

## Links

- Parent epic [001 — Ask a bot for work](001-ask-a-bot-for-work.md).
- Depends on [066](066-draft-any-job-from-its-purpose-within-tuttis-limits.md).
- Requirements: [L2](../specs/L2.md) L2-028 AC2; L2-039 AC1; L2-051 AC1; L2-052 AC4, AC5.
- Design: [design: actions/execute-actions](../detailed-designs/actions/execute-actions/README.md), [design: actions/contain-untrusted-content](../detailed-designs/actions/contain-untrusted-content/README.md).
- Mocks: none named; this item adds no new screen state.

## Files likely to change

- `src/TuttiBot.Application/Research/ResearchRunKind.cs` (new)
- `src/TuttiBot.Application/Research/ResearchRunHandler.cs` (new)
- `src/TuttiBot.Application/Research/ResearchResultHandler.cs` (new)
- `src/TuttiBot.Application/Research/ResearchPrompt.cs` (new)
- `src/TuttiBot.Application/Research/ResearchSchema.cs` (new)
- `src/TuttiBot.Application/Research/IResearchStore.cs` (new)
- `src/TuttiBot.Application/Research/ResearchModule.cs` (new)
- `src/TuttiBot.Infrastructure/Data/SqliteResearchStore.cs` (new)
- `src/TuttiBot.Infrastructure/Data/SqliteResearchStoreModule.cs` (new)
- `tests/TuttiBot.Host.Tests/ResearchJobTests.cs` (new)

## Acceptance test to write first

- File: `tests/TuttiBot.Host.Tests/ResearchJobTests.cs`
- Test: `A_research_prompt_holds_only_the_question_and_watch_fields`
- Expected failure before the change: `research.run` is not a registered kind, so no job is sent.

## Cases

- Page objects: none; checked at the code or host boundary.
- Success: The job requires `agent:tutti-bot-research`; its summary, findings and addresses are saved as from the web.
- Failure: Without a recorded containment check nothing is sent and the bot says why.
- Recovery: A restart while the job runs saves the result once and sends no second job.

## Acceptance criteria

- [x] The test above was seen to fail for that reason and now passes.
- [x] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [x] L2-039 AC1: Given any job prompt or draft, when inspected, then it holds no email, WhatsApp, payment or account credential.
- [x] L2-052 AC4: Given a research job prompt, when inspected, then it holds only the question and needed watchlist fields, with no memory, contact, chat or secret.
- [x] L2-052 AC5: Given research results, when stored, then they are marked as from the web with their addresses and no memory records them as the owner's words.
- [x] L2-028 AC2 (research results have a schema): Given a job that needs structured results, when sent, then it has `output.schema` and the host also validates the result.
- [x] L2-051 AC1: Given any such job, when sent, then `requiredCapabilities` holds the matching `agent:` capability.
- [x] `npm ci` and `npm test` pass (run where IPv6 is absent, so the two IPv6 cases of `StartFailureTests` could not run).
- [x] The change is UTF-8 text, tests included, with no binary file. It is 45 KiB: it was committed directly, so the 24 KiB limit for patches passed between jobs was not needed.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
