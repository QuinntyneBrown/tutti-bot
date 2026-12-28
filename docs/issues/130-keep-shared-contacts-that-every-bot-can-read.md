# 130 Keep shared contacts that every bot can read

**Status:** Completed

**Type:** Slice

**Journey:** Be reminded of follow-ups

**Effort:** 1

## Goal

Bots add, update and query contacts through a fixed catalogue.

## Links

- Parent epic [024 — Be reminded of follow-ups](024-be-reminded-of-follow-ups.md).
- Depends on [062](062-build-the-prompt-from-separate-sections-with-a-budget.md), [074](074-decide-run-or-ask-by-policy-and-keep-action-states.md).
- Requirements: [L2](../specs/L2.md) L2-023 AC1, AC3, AC6; L2-024 AC1, AC2, AC3, AC5.
- Design: [design: records/shared-records](../detailed-designs/records/shared-records/README.md).
- Mocks: none named; this item adds no new screen state.

## Files likely to change

- `src/TuttiBot.Domain/Records/Contact.cs` (new)
- `src/TuttiBot.Application/Records/RecordsKinds.cs` (new)
- `src/TuttiBot.Application/Records/RecordQueryCatalog.cs` (new)
- `src/TuttiBot.Application/Records/RecordWriteHandler.cs` (new)
- `src/TuttiBot.Application/Records/IRecordStore.cs` (new)
- `src/TuttiBot.Application/Records/RecordsModule.cs` (new)
- `src/TuttiBot.Infrastructure/Data/SqliteRecordStore.cs` (new)
- `src/TuttiBot.Infrastructure/Data/SqliteRecordStoreModule.cs` (new)
- `tests/TuttiBot.Host.Tests/SharedRecordsTests.cs` (new)

## Acceptance test to write first

- File: `tests/TuttiBot.Host.Tests/SharedRecordsTests.cs`
- Test: `A_record_one_bot_writes_is_read_by_another`
- Expected failure before the change: the records kinds are not registered.

## Cases

- Page objects: none; checked at the code or host boundary.
- Success: Writes are logged and run; a query's rows reach the next step, at most 50 with a count of the rest.
- Failure: A free-form query or SQL text executes nothing; a record from outside text is marked.
- Recovery: A repeated wake-up writes the record once.

## Acceptance criteria

- [x] The test above was seen to fail for that reason and now passes.
- [x] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [x] L2-023 AC1: Given a contact added by one bot, when another bot reads contacts, then it sees the same record.
- [x] L2-023 AC3: Given a record written by a bot, when viewed, then it shows which bot wrote it, when and from which source.
- [x] L2-023 AC6: Given a record written from a wake-up that held untrusted text, when saved, then it carries the untrusted mark until the owner confirms it.
- [x] L2-024 AC1: Given a model answer that contains SQL or an unknown query name, when processed, then nothing is executed.
- [x] L2-024 AC2: Given query arguments with quotes or SQL fragments, when the query runs, then they are treated as values.
- [x] L2-024 AC3: Given a query with more than 50 results, when run, then at most 50 are returned with a count of the rest.
- [x] L2-024 AC5: Given the model needs more shared data, when it proposes `records.query` with a defined query name, then the results are included in the next step.
- [x] `npm ci` and `npm test` pass (run where IPv6 is absent, so the two IPv6 cases of `StartFailureTests` could not run).
- [x] The change is UTF-8 text, tests included, with no binary file. It is 47 KiB: it was committed directly, so the 24 KiB limit for patches passed between jobs was not needed.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
