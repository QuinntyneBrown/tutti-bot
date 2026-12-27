# 145 Read and filter the action log

**Status:** Open

**Type:** Slice

**Journey:** Review the action log

**Effort:** 1

## Goal

The owner pages and filters the log.

## Links

- Parent epic [031 — Review the action log](031-review-the-action-log.md).
- Depends on [144](144-record-every-action-for-review.md).
- Requirements: [L2](../specs/L2.md) L2-040 AC3, AC6.
- Design: [design: actions/execute-actions](../detailed-designs/actions/execute-actions/README.md), [design system: table](../design-system/components/table.html), [design system: pagination](../design-system/components/pagination.html).
- Mocks: [action-log/default](../mocks/pages/action-log/default.html), [action-log/loading](../mocks/pages/action-log/loading.html), [action-log/empty](../mocks/pages/action-log/empty.html), [action-log/error](../mocks/pages/action-log/error.html), [action-log/no-results](../mocks/pages/action-log/no-results.html), [action-log/offline](../mocks/pages/action-log/offline.html), [action-log/focus](../mocks/pages/action-log/focus.html), [action-log/page-2](../mocks/pages/action-log/page-2.html).

## Files likely to change

- `src/TuttiBot.Host/Features/ActionLog/ActionLogEndpoints.cs` (new)
- `src/tutti-bot-web/projects/app/src/app/features/action-log/action-log-page/action-log-page.ts`
- `src/tutti-bot-web/projects/app/src/app/features/action-log/action-log-page/action-log-page.html`
- `src/tutti-bot-web/projects/app/src/app/features/action-log/action-log-page/action-log-page.scss`
- `src/tutti-bot-web/projects/app/src/app/features/action-log/action-log-api.ts` (new)
- `src/tutti-bot-web/projects/app/src/app/features/action-log/action-log.routes.ts`
- `tests/e2e/pages/action-log-page.ts` (new)
- `tests/e2e/journeys/action-log.spec.ts` (new)

## Acceptance test to write first

- File: `tests/e2e/journeys/action-log.spec.ts`
- Test: `the log filters by bot, kind and outcome, 50 a page`
- Expected failure before the change: the screen says "Not built yet".

## Cases

- Page objects: `action-log-page.ts`.
- Success: `ActionLogPage.filter()` narrows the entries.
- Failure: No match shows no results.
- Recovery: A failed load offers Try again.

## Acceptance criteria

- [ ] The test above was seen to fail for that reason and now passes.
- [ ] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [ ] L2-040 AC3: Given the log view, when filtered by bot, kind or outcome, then only matching entries show, 50 a page.
- [ ] L2-040 AC6: The screens this item changes are usable at 360, 576, 768, 992 and 1200 px, with no sideways scroll or clipped control.
- [ ] The screen matches the named mock states and passes the accessibility check in both themes.
- [ ] `npm ci` and `npm test` pass.
- [ ] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
