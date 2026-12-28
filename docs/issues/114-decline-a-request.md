# 114 Decline a request

**Status:** Completed

**Type:** Slice

**Journey:** Decline an action

**Effort:** 0.5

## Goal

Declining closes the request and nothing runs.

## Links

- Parent epic [015 — Decline an action](015-decline-an-action.md).
- Depends on [109](109-ask-before-research-that-follows-outside-text.md).
- Requirements: [L2](../specs/L2.md) L2-035 AC2; L2-036 AC4.
- Design: [design: actions/gate-and-approve](../detailed-designs/actions/gate-and-approve/README.md).
- Mocks: [approvals/declining](../mocks/pages/approvals/declining.html), [approvals/default](../mocks/pages/approvals/default.html), [notice approvals-toast/info](../mocks/notifications/approvals-toast/info.html).

## Files likely to change

- `src/TuttiBot.Application/Actions/ApprovalService.cs`
- `src/TuttiBot.Host/Features/Approvals/ApprovalEndpoints.cs`
- `src/tutti-bot-web/projects/app/src/app/features/approvals/approval-detail/approval-detail.ts`
- `src/tutti-bot-web/projects/app/src/app/features/approvals/approval-detail/approval-detail.html`
- `src/tutti-bot-web/projects/app/src/app/features/approvals/approval-detail/approval-detail.scss`
- `src/tutti-bot-web/projects/app/src/app/features/approvals/approvals-api.ts`
- `tests/TuttiBot.Host.Tests/DeclineTests.cs` (new)
- `tests/e2e/pages/approvals-page.ts`
- `tests/e2e/journeys/decline.spec.ts` (new)

## Acceptance test to write first

- File: `tests/TuttiBot.Host.Tests/DeclineTests.cs`
- Test: `A_declined_request_cannot_be_approved`
- Expected failure before the change: there is no decline route.

## Cases

- Page objects: `approvals-page.ts`.
- Success: `ApprovalsPage.decline()` shows Declined and the handler is never called.
- Failure: Approving a declined request from a stale tab runs nothing.
- Recovery: A restart keeps it Declined.

## Acceptance criteria

- [x] The test above passes. The decline route came with the approval gate, so it was not seen to fail for that reason here.
- [x] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [x] L2-035 AC2 (declined): Given a Waiting action, when approved, declined or expired, then it becomes Running, Declined or Expired.
- [x] L2-036 AC4 (declined): Given an approval used once or already declined or expired, when used again, then nothing runs.
- [x] The screen matches the named mock states and passes the accessibility check in both themes.
- [x] `npm ci` and `npm test` pass (run where IPv6 is absent, so the two IPv6 cases of `StartFailureTests` could not run).
- [x] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
