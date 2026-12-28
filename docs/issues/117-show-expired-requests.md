# 117 Show expired requests

**Status:** Completed

**Type:** Slice

**Journey:** Find a request expired

**Effort:** 0.5

## Goal

The owner sees which requests expired.

## Links

- Parent epic [017 — Find a request expired](017-find-a-request-expired.md).
- Depends on [116](116-expire-an-unanswered-request.md).
- Requirements: [L2](../specs/L2.md) L2-037 AC1, AC5.
- Design: [design: actions/gate-and-approve](../detailed-designs/actions/gate-and-approve/README.md), [design system: approval card](../design-system/components/approval-card.html).
- Mocks: [approvals/expired](../mocks/pages/approvals/expired.html).

## Files likely to change

- `src/tutti-bot-web/projects/app/src/app/features/approvals/approval-list/approval-list.ts`
- `src/tutti-bot-web/projects/app/src/app/features/approvals/approval-list/approval-list.html`
- `src/tutti-bot-web/projects/app/src/app/features/approvals/approval-list/approval-list.scss`
- `src/tutti-bot-web/projects/app/src/app/features/approvals/approval-detail/approval-detail.ts`
- `src/tutti-bot-web/projects/app/src/app/features/approvals/approval-detail/approval-detail.html`
- `src/tutti-bot-web/projects/app/src/app/features/approvals/approval-detail/approval-detail.scss`
- `tests/e2e/pages/approvals-page.ts`
- `tests/e2e/journeys/expired.spec.ts` (new)

## Acceptance test to write first

- File: `tests/e2e/journeys/expired.spec.ts`
- Test: `an expired request says so and offers no Approve`
- Expected failure before the change: expired requests look open.

## Cases

- Page objects: `approvals-page.ts`.
- Success: `ApprovalsPage` marks the request Expired at every width.
- Failure: Approve from a stale tab shows "expired" and nothing runs.
- Recovery: Reloading shows the same state.

## Acceptance criteria

- [x] The test above was seen to fail for that reason and now passes.
- [x] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [x] L2-037 AC1 (owner sees): Given a request made 24 hours ago, when the check runs, then it becomes Expired and the owner sees it as expired.
- [x] L2-037 AC5 (Approvals screen): The screens this item changes are usable at 360, 576, 768, 992 and 1200 px, with no sideways scroll or clipped control.
- [x] The screen matches the named mock states and passes the accessibility check in both themes.
- [x] `npm ci` and `npm test` pass (run where IPv6 is absent, so the two IPv6 cases of `StartFailureTests` could not run).
- [x] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
