# 169 End a meeting and read its minutes

**Status:** Open

**Type:** Slice

**Journey:** Hold a meeting with bots

**Effort:** 1

## Goal

The owner ends a meeting and reads the minutes.

## Links

- Parent epic [042 — Hold a meeting with bots](042-hold-a-meeting-with-bots.md).
- Depends on [168](168-start-a-meeting-and-follow-its-turns.md).
- Requirements: [L2](../specs/L2.md) L2-025 AC2, AC9.
- Design: [design: records/meetings](../detailed-designs/records/meetings/README.md).
- Mocks: [meetings/processing](../mocks/pages/meetings/processing.html), [meetings/minutes](../mocks/pages/meetings/minutes.html), [meetings/processing-failed](../mocks/pages/meetings/processing-failed.html), [dialog end-meeting/default](../mocks/dialogs/end-meeting/default.html), [dialog end-meeting/failed](../mocks/dialogs/end-meeting/failed.html), [notice meetings-toast/success](../mocks/notifications/meetings-toast/success.html).

## Files likely to change

- `src/TuttiBot.Host/Features/Meetings/MeetingEndpoints.cs`
- `src/tutti-bot-web/projects/app/src/app/features/meetings/meeting-page/meeting-page.ts`
- `src/tutti-bot-web/projects/app/src/app/features/meetings/meeting-page/meeting-page.html`
- `src/tutti-bot-web/projects/app/src/app/features/meetings/meeting-page/meeting-page.scss`
- `src/tutti-bot-web/projects/app/src/app/features/meetings/end-meeting-dialog/end-meeting-dialog.ts` (new)
- `src/tutti-bot-web/projects/app/src/app/features/meetings/end-meeting-dialog/end-meeting-dialog.html` (new)
- `src/tutti-bot-web/projects/app/src/app/features/meetings/end-meeting-dialog/end-meeting-dialog.scss` (new)
- `src/tutti-bot-web/projects/app/src/app/features/meetings/meetings-api.ts`
- `tests/e2e/pages/meetings-page.ts`
- `tests/e2e/journeys/minutes.spec.ts` (new)

## Acceptance test to write first

- File: `tests/e2e/journeys/minutes.spec.ts`
- Test: `ending a meeting shows its minutes with participants and date`
- Expected failure before the change: the meeting cannot be ended.

## Cases

- Page objects: `meetings-page.ts`.
- Success: `MeetingsPage.end()` shows processing and then minutes.
- Failure: A failed processing shows why.
- Recovery: A failed end keeps the meeting open.

## Acceptance criteria

- [ ] The test above was seen to fail for that reason and now passes.
- [ ] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [ ] L2-025 AC2: Given the owner ends the meeting, when processing completes, then exactly one minutes record exists and lists the participants and date.
- [ ] L2-025 AC9: The screens this item changes are usable at 360, 576, 768, 992 and 1200 px, with no sideways scroll or clipped control.
- [ ] The screen matches the named mock states and passes the accessibility check in both themes.
- [ ] `npm ci` and `npm test` pass.
- [ ] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
