# 146 Open one action log entry

**Status:** Open

**Type:** Slice

**Journey:** Review the action log

**Effort:** 0.5

## Goal

An entry shows everything recorded, redacted where its bot was deleted.

## Links

- Parent epic [031 — Review the action log](031-review-the-action-log.md).
- Depends on [145](145-read-and-filter-the-action-log.md).
- Requirements: [L2](../specs/L2.md) L2-040 AC1.
- Design: [design: actions/execute-actions](../detailed-designs/actions/execute-actions/README.md), [design system: drawer](../design-system/components/drawer.html).
- Mocks: [dialog action-entry/default](../mocks/dialogs/action-entry/default.html), [dialog action-entry/rejected](../mocks/dialogs/action-entry/rejected.html), [dialog action-entry/redacted](../mocks/dialogs/action-entry/redacted.html).

## Files likely to change

- `src/TuttiBot.Host/Features/ActionLog/ActionLogEndpoints.cs`
- `src/tutti-bot-web/projects/app/src/app/features/action-log/action-log-page/action-log-page.ts`
- `src/tutti-bot-web/projects/app/src/app/features/action-log/action-log-page/action-log-page.html`
- `src/tutti-bot-web/projects/app/src/app/features/action-log/action-log-page/action-log-page.scss`
- `src/tutti-bot-web/projects/app/src/app/features/action-log/action-entry-drawer/action-entry-drawer.ts` (new)
- `src/tutti-bot-web/projects/app/src/app/features/action-log/action-entry-drawer/action-entry-drawer.html` (new)
- `src/tutti-bot-web/projects/app/src/app/features/action-log/action-entry-drawer/action-entry-drawer.scss` (new)
- `src/tutti-bot-web/projects/app/src/app/features/action-log/action-log-api.ts`
- `tests/e2e/pages/action-log-page.ts`
- `tests/e2e/journeys/action-entry.spec.ts` (new)

## Acceptance test to write first

- File: `tests/e2e/journeys/action-entry.spec.ts`
- Test: `an entry shows reason, decision, channel and times`
- Expected failure before the change: rows do not open.

## Cases

- Page objects: `action-log-page.ts`.
- Success: `ActionLogPage.open()` shows the entry.
- Failure: A rejected action says why.
- Recovery: A failed load can be tried again.

## Acceptance criteria

- [ ] The test above was seen to fail for that reason and now passes.
- [ ] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [ ] L2-040 AC1: Given an action in any end state, when the log is read, then it shows bot, kind, content, reason, policy result, approval decision and channel, outcome and times.
- [ ] The screen matches the named mock states and passes the accessibility check in both themes.
- [ ] `npm ci` and `npm test` pass.
- [ ] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
