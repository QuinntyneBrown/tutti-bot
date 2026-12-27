# 163 Confirm details from untrusted sources before they are trusted

**Status:** Open

**Type:** Slice

**Journey:** Confirm details from untrusted sources

**Effort:** 0.5

## Goal

Unconfirmed records stay fenced in prompts and asking rules apply until the owner confirms.

## Links

- Parent epic [041 — Confirm details from untrusted sources](041-confirm-details-from-untrusted-sources.md).
- Depends on [133](133-add-contacts-and-due-events-to-the-prompt.md), [162](162-browse-edit-and-confirm-life-events.md).
- Requirements: [L2](../specs/L2.md) L2-009 AC6; L2-023 AC6.
- Design: [design: actions/contain-untrusted-content](../detailed-designs/actions/contain-untrusted-content/README.md).
- Mocks: [dialog contact/untrusted](../mocks/dialogs/contact/untrusted.html).

## Files likely to change

- `src/TuttiBot.Application/Records/RecordsSection.cs`
- `src/TuttiBot.Application/Records/RecordService.cs`
- `src/TuttiBot.Application/Records/RecordQueryCatalog.cs`
- `tests/TuttiBot.Host.Tests/UnconfirmedRecordTests.cs` (new)

## Acceptance test to write first

- File: `tests/TuttiBot.Host.Tests/UnconfirmedRecordTests.cs`
- Test: `An_unconfirmed_record_taints_the_wake_up_that_reads_it`
- Expected failure before the change: query rows are not fenced.

## Cases

- Page objects: none; checked at the code or host boundary.
- Success: A confirmed record is treated as the owner's; an unconfirmed one is fenced and taints.
- Failure: An email built from an unconfirmed address asks even with a run override.
- Recovery: A restart keeps marks and confirmations.

## Acceptance criteria

- [ ] The test above was seen to fail for that reason and now passes.
- [ ] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [ ] L2-023 AC6: Given a record written from a wake-up that held untrusted text, when saved, then it carries the untrusted mark until the owner confirms it.
- [ ] L2-009 AC6: Given any included text, message, memory or record carries the untrusted mark, when the step runs, then the wake-up is marked as having held untrusted text.
- [ ] The screen matches the named mock states and passes the accessibility check in both themes.
- [ ] `npm ci` and `npm test` pass.
- [ ] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
