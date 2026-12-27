# 158 Browse and search contacts

**Status:** Open

**Type:** Slice

**Journey:** Keep shared records

**Effort:** 1

## Goal

The owner searches contacts and opens one with its writer, source and life events.

## Links

- Parent epic [040 — Keep shared records](040-keep-shared-records.md).
- Depends on [132](132-wake-follow-up-bots-for-birthdays-and-renewals.md).
- Requirements: [L2](../specs/L2.md) L2-023 AC3, AC7.
- Design: [design: records/shared-records](../detailed-designs/records/shared-records/README.md), [design system: table](../design-system/components/table.html), [design system: drawer](../design-system/components/drawer.html).
- Mocks: [records/default](../mocks/pages/records/default.html), [records/loading](../mocks/pages/records/loading.html), [records/empty](../mocks/pages/records/empty.html), [records/error](../mocks/pages/records/error.html), [records/offline](../mocks/pages/records/offline.html), [records/focus](../mocks/pages/records/focus.html), [dialog contact/default](../mocks/dialogs/contact/default.html).

## Files likely to change

- `src/TuttiBot.Host/Features/Records/ContactEndpoints.cs` (new)
- `src/TuttiBot.Application/Records/RecordService.cs` (new)
- `src/tutti-bot-web/projects/app/src/app/features/records/records-page/records-page.ts`
- `src/tutti-bot-web/projects/app/src/app/features/records/records-page/records-page.html`
- `src/tutti-bot-web/projects/app/src/app/features/records/records-page/records-page.scss`
- `src/tutti-bot-web/projects/app/src/app/features/records/contact-drawer/contact-drawer.ts` (new)
- `src/tutti-bot-web/projects/app/src/app/features/records/contact-drawer/contact-drawer.html` (new)
- `src/tutti-bot-web/projects/app/src/app/features/records/contact-drawer/contact-drawer.scss` (new)
- `src/tutti-bot-web/projects/app/src/app/features/records/records-api.ts` (new)
- `src/tutti-bot-web/projects/app/src/app/features/records/records.routes.ts`
- `tests/e2e/pages/records-page.ts` (new)
- `tests/e2e/journeys/records-contacts.spec.ts` (new)

## Acceptance test to write first

- File: `tests/e2e/journeys/records-contacts.spec.ts`
- Test: `a contact a bot wrote shows with its writer at every width`
- Expected failure before the change: the screen says "Not built yet".

## Cases

- Page objects: `records-page.ts`.
- Success: `RecordsPage.search()` and `open()` show the contact.
- Failure: A failed load offers Try again.
- Recovery: Try again loads the list once.

## Acceptance criteria

- [ ] The test above was seen to fail for that reason and now passes.
- [ ] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [ ] L2-023 AC3: Given a record written by a bot, when viewed, then it shows which bot wrote it, when and from which source.
- [ ] L2-023 AC7: The screens this item changes are usable at 360, 576, 768, 992 and 1200 px, with no sideways scroll or clipped control.
- [ ] The screen matches the named mock states and passes the accessibility check in both themes.
- [ ] `npm ci` and `npm test` pass.
- [ ] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
