# 142 Delete a memory from the screen

**Status:** Completed

**Type:** Slice

**Journey:** Delete a memory

**Effort:** 0.5

## Goal

The owner deletes a memory after a confirmation.

## Links

- Parent epic [029 — Delete a memory](029-delete-a-memory.md).
- Depends on [141](141-correct-a-memory.md).
- Requirements: [L2](../specs/L2.md) L2-022 AC1, AC3, AC5.
- Design: [design: memory/recall-and-manage](../detailed-designs/memory/recall-and-manage/README.md), [design system: dialog](../design-system/components/dialog.html).
- Mocks: [dialog delete-memory/default](../mocks/dialogs/delete-memory/default.html), [dialog delete-memory/busy](../mocks/dialogs/delete-memory/busy.html), [dialog delete-memory/failed](../mocks/dialogs/delete-memory/failed.html), [memories/default](../mocks/pages/memories/default.html), [notice memories-toast/deleted](../mocks/notifications/memories-toast/deleted.html).

## Files likely to change

- `src/tutti-bot-web/projects/app/src/app/features/memories/memories-page/memories-page.ts`
- `src/tutti-bot-web/projects/app/src/app/features/memories/memories-page/memories-page.html`
- `src/tutti-bot-web/projects/app/src/app/features/memories/memories-page/memories-page.scss`
- `src/tutti-bot-web/projects/app/src/app/features/memories/delete-memory-dialog/delete-memory-dialog.ts` (new)
- `src/tutti-bot-web/projects/app/src/app/features/memories/delete-memory-dialog/delete-memory-dialog.html` (new)
- `src/tutti-bot-web/projects/app/src/app/features/memories/delete-memory-dialog/delete-memory-dialog.scss` (new)
- `src/tutti-bot-web/projects/app/src/app/features/memories/memories-api.ts`
- `tests/e2e/pages/memories-page.ts`
- `tests/e2e/journeys/memory-delete.spec.ts` (new)

## Acceptance test to write first

- File: `tests/e2e/journeys/memory-delete.spec.ts`
- Test: `a deleted memory leaves the list after confirmation`
- Expected failure before the change: there is no delete button.

## Cases

- Page objects: `memories-page.ts`.
- Success: `MemoriesPage.delete()` removes the row and the next reply does not use it.
- Failure: Cancel keeps it and returns focus.
- Recovery: A failed delete keeps the row and offers Delete again.

## Acceptance criteria

- [x] The test above was seen to fail for that reason and now passes.
- [x] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [x] L2-022 AC1: Given a memory, when the owner confirms deletion, then its text and vector are erased and the next recall does not return it.
- [x] L2-022 AC3: Given the confirmation dialog, when shown, then it states that the chat message remains and that prompts already sent stay in Tutti's history and with the AI provider.
- [x] L2-022 AC5: The screens this item changes are usable at 360, 576, 768, 992 and 1200 px, with no sideways scroll or clipped control.
- [x] The screen matches the named mock states and passes the accessibility check in both themes.
- [x] `npm ci` and `npm test` pass (run where IPv6 is absent, so the two IPv6 cases of `StartFailureTests` could not run).
- [x] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
