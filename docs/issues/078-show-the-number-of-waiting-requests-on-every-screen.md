# 078 Show the number of waiting requests on every screen

**Status:** Completed

**Type:** Slice

**Journey:** Approve an action

**Effort:** 0.5

## Goal

The waiting count is visible everywhere and links to Approvals.

## Links

- Parent epic [002 — Approve an action](002-approve-an-action.md).
- Depends on [077](077-approve-a-request-on-screen.md).
- Requirements: [L2](../specs/L2.md) L2-041 AC3; L2-067 AC3.
- Design: [design: web/application-shell](../detailed-designs/web/application-shell/README.md), [design system: app shell](../design-system/components/app-shell.html), [design system: badge](../design-system/components/badge.html).
- Mocks: [notice toast/approval](../mocks/notifications/toast/approval.html), [notice toast/info](../mocks/notifications/toast/info.html), [notice toast/success](../mocks/notifications/toast/success.html).

## Files likely to change

- `src/tutti-bot-web/projects/app/src/app/shell/shell.html`
- `src/tutti-bot-web/projects/app/src/app/shell/shell.ts`
- `src/tutti-bot-web/projects/app/src/app/shell/approval-badge/approval-badge.ts` (new)
- `src/tutti-bot-web/projects/app/src/app/shell/approval-badge/approval-badge.html` (new)
- `src/tutti-bot-web/projects/app/src/app/shell/approval-badge/approval-badge.scss` (new)
- `src/TuttiBot.Host/Features/Approvals/ApprovalCountEndpoints.cs` (new)
- `tests/e2e/pages/shell-page.ts`
- `tests/e2e/journeys/approval-count.spec.ts` (new)

## Acceptance test to write first

- File: `tests/e2e/journeys/approval-count.spec.ts`
- Test: `a new request raises the count on the bots screen and announces it`
- Expected failure before the change: the shell shows no count.

## Cases

- Page objects: `shell-page.ts`.
- Success: `ShellPage.approvalCount` shows 1 on any screen and leads to `/approvals`; the toast does not move focus.
- Failure: With the host down the last count stays and is marked stale by the offline banner.
- Recovery: After reconnect the count is read again.

## Acceptance criteria

- [x] The test above was seen to fail for that reason and now passes.
- [x] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [x] L2-041 AC3: Given pending approvals, when on any screen, then their number is visible and links to them.
- [x] L2-067 AC3 (approval requests): Given a new reply, approval request or failure, when it appears, then it is announced politely without moving focus.
- [x] The screen matches the named mock states and passes the accessibility check in both themes.
- [x] `npm ci` and `npm test` pass (run where IPv6 is absent, so the two IPv6 cases of `StartFailureTests` could not run).
- [x] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
