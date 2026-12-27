# 076 Show waiting requests with their whole content

**Status:** Open

**Type:** Slice

**Journey:** Approve an action

**Effort:** 1

## Goal

The Approvals screen lists requests and shows bot, kind, reason, whole content and expiry.

## Links

- Parent epic [002 — Approve an action](002-approve-an-action.md).
- Depends on [075](075-bind-each-approval-to-the-exact-content.md).
- Requirements: [L2](../specs/L2.md) L2-035 AC5; L2-036 AC6; L2-042 AC1, AC4; L2-044 AC3.
- Design: [design: actions/gate-and-approve](../detailed-designs/actions/gate-and-approve/README.md), [design: web/application-shell](../detailed-designs/web/application-shell/README.md), [design system: split view](../design-system/components/split-view.html), [design system: approval card](../design-system/components/approval-card.html).
- Mocks: [approvals/default](../mocks/pages/approvals/default.html), [approvals/loading](../mocks/pages/approvals/loading.html), [approvals/empty](../mocks/pages/approvals/empty.html), [approvals/error](../mocks/pages/approvals/error.html).

## Files likely to change

- `src/tutti-bot-web/projects/app/src/app/features/approvals/approvals-page/approvals-page.ts`
- `src/tutti-bot-web/projects/app/src/app/features/approvals/approvals-page/approvals-page.html`
- `src/tutti-bot-web/projects/app/src/app/features/approvals/approvals-page/approvals-page.scss`
- `src/tutti-bot-web/projects/app/src/app/features/approvals/approval-list/approval-list.ts` (new)
- `src/tutti-bot-web/projects/app/src/app/features/approvals/approval-list/approval-list.html` (new)
- `src/tutti-bot-web/projects/app/src/app/features/approvals/approval-list/approval-list.scss` (new)
- `src/tutti-bot-web/projects/app/src/app/features/approvals/approval-detail/approval-detail.ts` (new)
- `src/tutti-bot-web/projects/app/src/app/features/approvals/approval-detail/approval-detail.html` (new)
- `src/tutti-bot-web/projects/app/src/app/features/approvals/approval-detail/approval-detail.scss` (new)
- `src/tutti-bot-web/projects/app/src/app/features/approvals/approvals-api.ts` (new)
- `src/tutti-bot-web/projects/app/src/app/features/approvals/approval.ts` (new)
- `src/tutti-bot-web/projects/app/src/app/features/approvals/approvals.routes.ts`
- `tests/e2e/pages/approvals-page.ts` (new)
- `tests/e2e/journeys/approvals-read.spec.ts` (new)
- `src/TuttiBot.Host/Features/Approvals/ApprovalEndpoints.cs`

## Acceptance test to write first

- File: `tests/e2e/journeys/approvals-read.spec.ts`
- Test: `a waiting email request shows recipient, subject and body in full`
- Expected failure before the change: the screen says "Not built yet".

## Cases

- Page objects: `approvals-page.ts`.
- Success: `ApprovalsPage` shows the whole synthetic request untruncated at every width, list and detail side by side from 992 px.
- Failure: A failed load shows the error pattern with Try again.
- Recovery: Try again after the host returns shows the request.

## Acceptance criteria

- [ ] The test above was seen to fail for that reason and now passes.
- [ ] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [ ] L2-042 AC1: Given a pending request, when opened, then the whole recipient, price and text are shown without truncation.
- [ ] L2-042 AC4 (Approvals list and detail): The screens this item changes are usable at 360, 576, 768, 992 and 1200 px, with no sideways scroll or clipped control.
- [ ] L2-035 AC5 (Approvals screen): The screens this item changes are usable at 360, 576, 768, 992 and 1200 px, with no sideways scroll or clipped control.
- [ ] L2-036 AC6 (Approvals screen): The screens this item changes are usable at 360, 576, 768, 992 and 1200 px, with no sideways scroll or clipped control.
- [ ] L2-044 AC3 (Approvals): Given a width of 992 px or more, when list and detail screens are shown, then both panels are visible.
- [ ] The screen matches the named mock states and passes the accessibility check in both themes.
- [ ] `npm ci` and `npm test` pass.
- [ ] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
