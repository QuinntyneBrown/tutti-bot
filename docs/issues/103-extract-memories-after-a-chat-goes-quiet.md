# 103 Extract memories after a chat goes quiet

**Status:** Completed

**Type:** Slice

**Journey:** Be remembered by a bot

**Effort:** 1

## Goal

One extraction job over new messages saves memories with their source and time.

## Links

- Parent epic [013 — Be remembered by a bot](013-be-remembered-by-a-bot.md).
- Depends on [082](082-wake-the-bot-when-its-job-ends-and-post-the-result-in-the-chat.md).
- Requirements: [L2](../specs/L2.md) L2-015 AC1; L2-016 AC1, AC2, AC3, AC4, AC5, AC6, AC7.
- Design: [design: memory/remember](../detailed-designs/memory/remember/README.md), [ADR 0012](../adr/0012-ui-sign-in-and-design-system.md).
- Mocks: none named; this item adds no new screen state.

## Files likely to change

- `src/TuttiBot.Domain/Memories/Memory.cs` (new)
- `src/TuttiBot.Application/Memory/ExtractionPrompt.cs` (new)
- `src/TuttiBot.Application/Memory/ExtractionService.cs` (new)
- `src/TuttiBot.Application/Memory/ExtractionResultHandler.cs` (new)
- `src/TuttiBot.Application/Memory/IMemoryStore.cs` (new)
- `src/TuttiBot.Application/Memory/MemoryModule.cs` (new)
- `src/TuttiBot.Infrastructure/Data/SqliteMemoryStore.cs` (new)
- `src/TuttiBot.Infrastructure/Data/SqliteMemoryStoreModule.cs` (new)
- `src/TuttiBot.Host/Background/ExtractionScheduler.cs` (new)
- `src/TuttiBot.Host/Background/ExtractionSchedulerModule.cs` (new)
- `tests/TuttiBot.Host.Tests/ExtractionTests.cs` (new)

## Acceptance test to write first

- File: `tests/TuttiBot.Host.Tests/ExtractionTests.cs`
- Test: `A_quiet_conversation_is_extracted_once_and_old_messages_not_again`
- Expected failure before the change: nothing is extracted.

## Cases

- Page objects: none; checked at the code or host boundary.
- Success: After 10 quiet minutes one job runs and the facts carry their source message.
- Failure: Unusable output stores nothing and is logged; secrets are never stored.
- Recovery: A stop during the job applies the result once.

## Acceptance criteria

- [x] The test above was seen to fail for that reason and now passes.
- [x] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [x] L2-016 AC1: Given a conversation with new messages, when 10 minutes pass without a message, then one extraction job runs over the unprocessed messages.
- [x] L2-016 AC2: Given messages arrive every 9 minutes, when that continues, then no extraction starts.
- [x] L2-016 AC3: Given a restart before extraction, when the host starts, then the unprocessed messages are still extracted once.
- [x] L2-016 AC4: Given messages or passages with the untrusted mark, when the extraction prompt is built, then they are left out of it.
- [x] L2-016 AC5: Given the extraction job fails, when it is retried later, then the messages remain unprocessed until one attempt succeeds.
- [x] L2-016 AC6: Given unprocessed messages longer than the prompt budget, when extraction runs, then they are split into ordered parts that each fit, and every part is processed.
- [x] L2-016 AC7: Given contacts, goals, prices and job states, when extraction and comparison run, then they are read from their records and not stored as memories.
- [x] L2-015 AC1: Given any chat or WhatsApp message from the owner or a bot reply, when it happens, then it is stored with bot, conversation, sender, channel and time.
- [x] `npm ci` and `npm test` pass (run where IPv6 is absent, so the two IPv6 cases of `StartFailureTests` could not run).
- [x] The change is UTF-8 text, tests included, with no binary file. It is 43 KiB: it was committed directly, so the 24 KiB limit for patches passed between jobs was not needed.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
