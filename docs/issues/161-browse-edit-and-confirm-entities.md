# 161 Browse, edit and confirm entities

**Status:** Open

**Type:** Slice

**Journey:** Keep shared records

**Effort:** 1

## Goal

Entities are listed, added, edited and confirmed.

## Links

- Parent epic [040 — Keep shared records](040-keep-shared-records.md).
- Depends on [160](160-delete-a-shared-record.md).
- Requirements: [L2](../specs/L2.md) L2-023 AC6, AC7.
- Design: [design: records/shared-records](../detailed-designs/records/shared-records/README.md), [ADR 0023](../adr/0023-choices-the-delivery-plan-makes.md).
- Mocks: [records/entities](../mocks/pages/records/entities.html), [dialog entity/default](../mocks/dialogs/entity/default.html), [dialog entity/untrusted](../mocks/dialogs/entity/untrusted.html), [dialog record-editor/new-entity](../mocks/dialogs/record-editor/new-entity.html).

## Files likely to change

- `src/TuttiBot.Host/Features/Records/EntityEndpoints.cs` (new)
- `src/TuttiBot.Application/Records/RecordService.cs`
- `src/tutti-bot-web/projects/app/src/app/features/records/records-page/records-page.ts`
- `src/tutti-bot-web/projects/app/src/app/features/records/records-page/records-page.html`
- `src/tutti-bot-web/projects/app/src/app/features/records/records-page/records-page.scss`
- `src/tutti-bot-web/projects/app/src/app/features/records/entity-drawer/entity-drawer.ts` (new)
- `src/tutti-bot-web/projects/app/src/app/features/records/entity-drawer/entity-drawer.html` (new)
- `src/tutti-bot-web/projects/app/src/app/features/records/entity-drawer/entity-drawer.scss` (new)
- `src/tutti-bot-web/projects/app/src/app/features/records/record-editor/record-editor.ts`
- `src/tutti-bot-web/projects/app/src/app/features/records/record-editor/record-editor.html`
- `src/tutti-bot-web/projects/app/src/app/features/records/record-editor/record-editor.scss`
- `src/tutti-bot-web/projects/app/src/app/features/records/records-api.ts`
- `tests/e2e/pages/records-page.ts`
- `tests/e2e/journeys/records-entities.spec.ts` (new)

## Acceptance test to write first

- File: `tests/e2e/journeys/records-entities.spec.ts`
- Test: `an entity is edited and confirmed at every width`
- Expected failure before the change: only contacts are shown.

## Cases

- Page objects: `records-page.ts`.
- Success: `RecordsPage` edits and confirms an entity.
- Failure: An empty name is refused with its reason.
- Recovery: A failed save keeps the values.

## Acceptance criteria

- [ ] The test above was seen to fail for that reason and now passes.
- [ ] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [ ] L2-023 AC6: Given a record written from a wake-up that held untrusted text, when saved, then it carries the untrusted mark until the owner confirms it.
- [ ] L2-023 AC7: The screens this item changes are usable at 360, 576, 768, 992 and 1200 px, with no sideways scroll or clipped control.
- [ ] The screen matches the named mock states and passes the accessibility check in both themes.
- [ ] `npm ci` and `npm test` pass.
- [ ] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
