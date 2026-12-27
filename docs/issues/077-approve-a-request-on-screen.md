# 077 Approve a request on screen

**Status:** Open

**Type:** Slice

**Journey:** Approve an action

**Effort:** 1

## Goal

The owner approves from the screen and sees what happened.

## Links

- Parent epic [002 — Approve an action](002-approve-an-action.md).
- Depends on [076](076-show-waiting-requests-with-their-whole-content.md).
- Requirements: [L2](../specs/L2.md) L2-035 AC2; L2-036 AC3; L2-042 AC2, AC3.
- Design: [design: actions/gate-and-approve](../detailed-designs/actions/gate-and-approve/README.md), [design system: approval card](../design-system/components/approval-card.html), [design system: toast](../design-system/components/toast.html).
- Mocks: [approvals/approving](../mocks/pages/approvals/approving.html), [approvals/approve-failed](../mocks/pages/approvals/approve-failed.html), [approvals/content-changed](../mocks/pages/approvals/content-changed.html), [approvals/focus](../mocks/pages/approvals/focus.html), [approvals/offline](../mocks/pages/approvals/offline.html), [approvals/tutti-stopped](../mocks/pages/approvals/tutti-stopped.html), [notice approvals-toast/success](../mocks/notifications/approvals-toast/success.html).

## Files likely to change

- `src/tutti-bot-web/projects/app/src/app/features/approvals/approval-detail/approval-detail.ts`
- `src/tutti-bot-web/projects/app/src/app/features/approvals/approval-detail/approval-detail.html`
- `src/tutti-bot-web/projects/app/src/app/features/approvals/approval-detail/approval-detail.scss`
- `src/tutti-bot-web/projects/app/src/app/features/approvals/approvals-api.ts`
- `tests/e2e/pages/approvals-page.ts`
- `tests/e2e/journeys/approve.spec.ts` (new)

## Acceptance test to write first

- File: `tests/e2e/journeys/approve.spec.ts`
- Test: `approving runs once and changed content shows the new request`
- Expected failure before the change: there is no Approve button.

## Cases

- Page objects: `approvals-page.ts`.
- Success: `ApprovalsPage.approve()` shows the busy state, then "Approved", and the count drops.
- Failure: Changed content shows "content changed", nothing runs and the new request is shown; a second click does nothing.
- Recovery: A failed answer keeps the request open and Approve works on retry.

## Acceptance criteria

- [ ] The test above was seen to fail for that reason and now passes.
- [ ] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [ ] L2-042 AC2: Given the content changed since it was shown, when the owner selects Approve, then nothing runs and the new request is shown.
- [ ] L2-042 AC3: Given Approve selected twice, when processed, then the action runs once.
- [ ] L2-036 AC3: Given the owner approves, when the handler receives the action, then it receives the approved content.
- [ ] L2-035 AC2 (approved): Given a Waiting action, when approved, declined or expired, then it becomes Running, Declined or Expired.
- [ ] The screen matches the named mock states and passes the accessibility check in both themes.
- [ ] `npm ci` and `npm test` pass.
- [ ] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
