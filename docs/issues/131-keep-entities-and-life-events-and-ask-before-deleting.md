# 131 Keep entities and life events, and ask before deleting

**Status:** Completed

**Type:** Slice

**Journey:** Be reminded of follow-ups

**Effort:** 1

## Goal

Bots keep entities and dated life events, and deletion waits for approval.

## Links

- Parent epic [024 — Be reminded of follow-ups](024-be-reminded-of-follow-ups.md).
- Depends on [126](126-try-an-unclear-send-again-only-with-a-new-approval.md), [130](130-keep-shared-contacts-that-every-bot-can-read.md).
- Requirements: [L2](../specs/L2.md) L2-023 AC2; L2-024 AC4; L2-052 AC5.
- Design: [design: records/shared-records](../detailed-designs/records/shared-records/README.md).
- Mocks: [approvals/delete-record](../mocks/pages/approvals/delete-record.html).

## Files likely to change

- `src/TuttiBot.Domain/Records/Entity.cs` (new)
- `src/TuttiBot.Domain/Records/LifeEvent.cs` (new)
- `src/TuttiBot.Application/Records/RecordsKinds.cs`
- `src/TuttiBot.Application/Records/RecordQueryCatalog.cs`
- `src/TuttiBot.Application/Records/RecordWriteHandler.cs`
- `src/TuttiBot.Application/Records/RecordDeleteHandler.cs` (new)
- `src/TuttiBot.Infrastructure/Data/SqliteRecordStore.cs`
- `src/tutti-bot-web/projects/app/src/app/features/approvals/approval-detail/approval-detail.ts`
- `src/tutti-bot-web/projects/app/src/app/features/approvals/approval-detail/approval-detail.html`
- `src/tutti-bot-web/projects/app/src/app/features/approvals/approval-detail/approval-detail.scss`
- `tests/e2e/pages/approvals-page.ts`
- `tests/TuttiBot.Host.Tests/LifeEventTests.cs` (new)

## Acceptance test to write first

- File: `tests/TuttiBot.Host.Tests/LifeEventTests.cs`
- Test: `A_proposed_delete_keeps_the_record_until_approved`
- Expected failure before the change: there is no delete kind.

## Cases

- Page objects: `approvals-page.ts`.
- Success: A life event names its date, title and contacts.
- Failure: Declining keeps the record.
- Recovery: A restart while waiting keeps the request and the record.

## Acceptance criteria

- [x] The test above was seen to fail for that reason and now passes.
- [x] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [x] L2-023 AC2: Given a life event, when saved, then it has a date, a title and the contacts involved, and is listed on each contact.
- [x] L2-024 AC4: Given `records.delete` is proposed, when the policy is ask, then the record stays until the owner approves.
- [x] L2-052 AC5 (records): Given research results, when stored, then they are marked as from the web with their addresses and no memory records them as the owner's words.
- [x] The screen matches the named mock states and passes the accessibility check in both themes.
- [x] `npm ci` and `npm test` pass (run where IPv6 is absent, so the two IPv6 cases of `StartFailureTests` could not run).
- [x] The change is UTF-8 text, tests included, with no binary file. It is 55 KiB: it was committed directly, so the 24 KiB limit for patches passed between jobs was not needed.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
