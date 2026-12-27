# 159 Add, edit and confirm contacts

**Status:** Open

**Type:** Slice

**Journey:** Keep shared records

**Effort:** 1

## Goal

The owner adds and edits contacts, chooses follow-up bots and confirms untrusted ones.

## Links

- Parent epic [040 — Keep shared records](040-keep-shared-records.md).
- Depends on [158](158-browse-and-search-contacts.md).
- Requirements: [L2](../specs/L2.md) L2-023 AC5, AC7.
- Design: [design: records/shared-records](../detailed-designs/records/shared-records/README.md), [ADR 0023](../adr/0023-choices-the-delivery-plan-makes.md), [design system: form field](../design-system/components/form-field.html).
- Mocks: [dialog record-editor/default](../mocks/dialogs/record-editor/default.html), [dialog record-editor/edit](../mocks/dialogs/record-editor/edit.html), [dialog record-editor/invalid](../mocks/dialogs/record-editor/invalid.html), [dialog record-editor/busy](../mocks/dialogs/record-editor/busy.html), [dialog record-editor/failed](../mocks/dialogs/record-editor/failed.html), [dialog contact/untrusted](../mocks/dialogs/contact/untrusted.html), [notice records-toast/success](../mocks/notifications/records-toast/success.html), [notice records-toast/confirmed](../mocks/notifications/records-toast/confirmed.html).

## Files likely to change

- `src/TuttiBot.Host/Features/Records/ContactEndpoints.cs`
- `src/TuttiBot.Host/Features/Records/RecordConfirmEndpoints.cs` (new)
- `src/TuttiBot.Application/Records/RecordService.cs`
- `src/tutti-bot-web/projects/app/src/app/features/records/contact-drawer/contact-drawer.ts`
- `src/tutti-bot-web/projects/app/src/app/features/records/contact-drawer/contact-drawer.html`
- `src/tutti-bot-web/projects/app/src/app/features/records/contact-drawer/contact-drawer.scss`
- `src/tutti-bot-web/projects/app/src/app/features/records/record-editor/record-editor.ts` (new)
- `src/tutti-bot-web/projects/app/src/app/features/records/record-editor/record-editor.html` (new)
- `src/tutti-bot-web/projects/app/src/app/features/records/record-editor/record-editor.scss` (new)
- `src/tutti-bot-web/projects/app/src/app/features/records/records-api.ts`
- `tests/e2e/pages/records-page.ts`
- `tests/TuttiBot.Host.Tests/ContactEditTests.cs` (new)
- `tests/e2e/journeys/contact-edit.spec.ts` (new)

## Acceptance test to write first

- File: `tests/TuttiBot.Host.Tests/ContactEditTests.cs`
- Test: `A_follow_up_date_without_a_chosen_bot_names_the_default_bot`
- Expected failure before the change: there is no write route.

## Cases

- Page objects: `records-page.ts`.
- Success: `RecordsPage.addContact()`, `edit()` and `confirm()` persist.
- Failure: Invalid fields are refused with reasons.
- Recovery: A failed save keeps the editor's values.

## Acceptance criteria

- [ ] The test above was seen to fail for that reason and now passes.
- [ ] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [ ] L2-023 AC5: Given a follow-up date on a record, when saved, then it names at least one bot to follow it up, the default bot unless the owner chooses.
- [ ] L2-023 AC7: The screens this item changes are usable at 360, 576, 768, 992 and 1200 px, with no sideways scroll or clipped control.
- [ ] The screen matches the named mock states and passes the accessibility check in both themes.
- [ ] `npm ci` and `npm test` pass.
- [ ] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
