# 162 Browse, edit and confirm life events

**Status:** Open

**Type:** Slice

**Journey:** Keep shared records

**Effort:** 1

## Goal

Life events with date, title and contacts are listed, edited and confirmed.

## Links

- Parent epic [040 — Keep shared records](040-keep-shared-records.md).
- Depends on [161](161-browse-edit-and-confirm-entities.md).
- Requirements: [L2](../specs/L2.md) L2-023 AC2, AC6, AC7.
- Design: [design: records/shared-records](../detailed-designs/records/shared-records/README.md).
- Mocks: [records/life-events](../mocks/pages/records/life-events.html), [dialog life-event/default](../mocks/dialogs/life-event/default.html), [dialog life-event/untrusted](../mocks/dialogs/life-event/untrusted.html), [dialog record-editor/new-event](../mocks/dialogs/record-editor/new-event.html).

## Files likely to change

- `src/TuttiBot.Host/Features/Records/LifeEventEndpoints.cs` (new)
- `src/TuttiBot.Application/Records/RecordService.cs`
- `src/tutti-bot-web/projects/app/src/app/features/records/records-page/records-page.ts`
- `src/tutti-bot-web/projects/app/src/app/features/records/records-page/records-page.html`
- `src/tutti-bot-web/projects/app/src/app/features/records/records-page/records-page.scss`
- `src/tutti-bot-web/projects/app/src/app/features/records/life-event-drawer/life-event-drawer.ts` (new)
- `src/tutti-bot-web/projects/app/src/app/features/records/life-event-drawer/life-event-drawer.html` (new)
- `src/tutti-bot-web/projects/app/src/app/features/records/life-event-drawer/life-event-drawer.scss` (new)
- `src/tutti-bot-web/projects/app/src/app/features/records/record-editor/record-editor.ts`
- `src/tutti-bot-web/projects/app/src/app/features/records/record-editor/record-editor.html`
- `src/tutti-bot-web/projects/app/src/app/features/records/record-editor/record-editor.scss`
- `src/tutti-bot-web/projects/app/src/app/features/records/records-api.ts`
- `tests/e2e/pages/records-page.ts`
- `tests/e2e/journeys/records-life-events.spec.ts` (new)

## Acceptance test to write first

- File: `tests/e2e/journeys/records-life-events.spec.ts`
- Test: `a life event shows on each contact involved`
- Expected failure before the change: there is no life events tab.

## Cases

- Page objects: `records-page.ts`.
- Success: `RecordsPage` adds an event and confirms an untrusted one.
- Failure: An impossible date is refused with its reason.
- Recovery: A failed save keeps the values.

## Acceptance criteria

- [ ] The test above was seen to fail for that reason and now passes.
- [ ] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [ ] L2-023 AC2: Given a life event, when saved, then it has a date, a title and the contacts involved, and is listed on each contact.
- [ ] L2-023 AC6: Given a record written from a wake-up that held untrusted text, when saved, then it carries the untrusted mark until the owner confirms it.
- [ ] L2-023 AC7: The screens this item changes are usable at 360, 576, 768, 992 and 1200 px, with no sideways scroll or clipped control.
- [ ] The screen matches the named mock states and passes the accessibility check in both themes.
- [ ] `npm ci` and `npm test` pass.
- [ ] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
