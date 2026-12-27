# 160 Delete a shared record

**Status:** Open

**Type:** Slice

**Journey:** Keep shared records

**Effort:** 0.5

## Goal

The owner deletes a record after confirming.

## Links

- Parent epic [040 — Keep shared records](040-keep-shared-records.md).
- Depends on [159](159-add-edit-and-confirm-contacts.md).
- Requirements: [L2](../specs/L2.md) L2-023 AC7.
- Design: [design: records/shared-records](../detailed-designs/records/shared-records/README.md), [design system: dialog](../design-system/components/dialog.html).
- Mocks: [dialog delete-record/default](../mocks/dialogs/delete-record/default.html), [dialog delete-record/busy](../mocks/dialogs/delete-record/busy.html), [dialog delete-record/failed](../mocks/dialogs/delete-record/failed.html), [notice records-toast/info](../mocks/notifications/records-toast/info.html).

## Files likely to change

- `src/TuttiBot.Host/Features/Records/ContactEndpoints.cs`
- `src/TuttiBot.Application/Records/RecordService.cs`
- `src/tutti-bot-web/projects/app/src/app/features/records/records-page/records-page.ts`
- `src/tutti-bot-web/projects/app/src/app/features/records/records-page/records-page.html`
- `src/tutti-bot-web/projects/app/src/app/features/records/records-page/records-page.scss`
- `src/tutti-bot-web/projects/app/src/app/features/records/delete-record-dialog/delete-record-dialog.ts` (new)
- `src/tutti-bot-web/projects/app/src/app/features/records/delete-record-dialog/delete-record-dialog.html` (new)
- `src/tutti-bot-web/projects/app/src/app/features/records/delete-record-dialog/delete-record-dialog.scss` (new)
- `src/tutti-bot-web/projects/app/src/app/features/records/records-api.ts`
- `tests/e2e/pages/records-page.ts`
- `tests/e2e/journeys/record-delete.spec.ts` (new)

## Acceptance test to write first

- File: `tests/e2e/journeys/record-delete.spec.ts`
- Test: `a deleted contact leaves the list`
- Expected failure before the change: there is no delete control.

## Cases

- Page objects: `records-page.ts`.
- Success: `RecordsPage.delete()` removes it.
- Failure: Cancel keeps it and returns focus.
- Recovery: A failed delete can be tried again.

## Acceptance criteria

- [ ] The test above was seen to fail for that reason and now passes.
- [ ] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [ ] L2-023 AC7: The screens this item changes are usable at 360, 576, 768, 992 and 1200 px, with no sideways scroll or clipped control.
- [ ] The screen matches the named mock states and passes the accessibility check in both themes.
- [ ] `npm ci` and `npm test` pass.
- [ ] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
