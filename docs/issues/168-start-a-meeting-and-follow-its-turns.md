# 168 Start a meeting and follow its turns

**Status:** Open

**Type:** Slice

**Journey:** Hold a meeting with bots

**Effort:** 1

## Goal

The owner starts a meeting with a warning about shared memories and watches each turn.

## Links

- Parent epic [042 — Hold a meeting with bots](042-hold-a-meeting-with-bots.md).
- Depends on [167](167-skip-a-bot-that-has-reached-its-limit.md).
- Requirements: [L2](../specs/L2.md) L2-025 AC8, AC9.
- Design: [design: records/meetings](../detailed-designs/records/meetings/README.md), [design system: list](../design-system/components/list.html), [design system: dialog](../design-system/components/dialog.html).
- Mocks: [meetings/default](../mocks/pages/meetings/default.html), [meetings/loading](../mocks/pages/meetings/loading.html), [meetings/empty](../mocks/pages/meetings/empty.html), [meetings/error](../mocks/pages/meetings/error.html), [meetings/offline](../mocks/pages/meetings/offline.html), [meetings/focus](../mocks/pages/meetings/focus.html), [meetings/live](../mocks/pages/meetings/live.html), [meetings/bot-answering](../mocks/pages/meetings/bot-answering.html), [meetings/skipped](../mocks/pages/meetings/skipped.html), [meetings/tutti-stopped](../mocks/pages/meetings/tutti-stopped.html), [dialog start-meeting/default](../mocks/dialogs/start-meeting/default.html), [dialog start-meeting/invalid](../mocks/dialogs/start-meeting/invalid.html), [dialog start-meeting/busy](../mocks/dialogs/start-meeting/busy.html), [dialog start-meeting/failed](../mocks/dialogs/start-meeting/failed.html).

## Files likely to change

- `src/TuttiBot.Host/Features/Meetings/MeetingEndpoints.cs`
- `src/tutti-bot-web/projects/app/src/app/features/meetings/meetings-page/meetings-page.ts`
- `src/tutti-bot-web/projects/app/src/app/features/meetings/meetings-page/meetings-page.html`
- `src/tutti-bot-web/projects/app/src/app/features/meetings/meetings-page/meetings-page.scss`
- `src/tutti-bot-web/projects/app/src/app/features/meetings/meeting-page/meeting-page.ts`
- `src/tutti-bot-web/projects/app/src/app/features/meetings/meeting-page/meeting-page.html`
- `src/tutti-bot-web/projects/app/src/app/features/meetings/meeting-page/meeting-page.scss`
- `src/tutti-bot-web/projects/app/src/app/features/meetings/start-meeting-dialog/start-meeting-dialog.ts` (new)
- `src/tutti-bot-web/projects/app/src/app/features/meetings/start-meeting-dialog/start-meeting-dialog.html` (new)
- `src/tutti-bot-web/projects/app/src/app/features/meetings/start-meeting-dialog/start-meeting-dialog.scss` (new)
- `src/tutti-bot-web/projects/app/src/app/features/meetings/meetings-api.ts` (new)
- `src/tutti-bot-web/projects/app/src/app/features/meetings/meetings.routes.ts`
- `tests/e2e/pages/meetings-page.ts` (new)
- `tests/e2e/journeys/meeting.spec.ts` (new)

## Acceptance test to write first

- File: `tests/e2e/journeys/meeting.spec.ts`
- Test: `a started meeting shows each turn without a reload`
- Expected failure before the change: the screens say "Not built yet".

## Cases

- Page objects: `meetings-page.ts`.
- Success: `MeetingsPage.start()` shows the warning and then the turns.
- Failure: Fewer than two bots or an empty topic is refused; a skipped bot shows why.
- Recovery: A failed start keeps the dialog values.

## Acceptance criteria

- [ ] The test above was seen to fail for that reason and now passes.
- [ ] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [ ] L2-025 AC8: Given the owner starts a meeting, when the start dialog is shown, then it warns that what a bot says can carry its memories to the other bots.
- [ ] L2-025 AC9: The screens this item changes are usable at 360, 576, 768, 992 and 1200 px, with no sideways scroll or clipped control.
- [ ] The screen matches the named mock states and passes the accessibility check in both themes.
- [ ] `npm ci` and `npm test` pass.
- [ ] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
