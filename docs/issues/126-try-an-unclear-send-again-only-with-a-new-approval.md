# 126 Try an unclear send again only with a new approval

**Status:** Completed

**Type:** Slice

**Journey:** Settle an unclear outcome

**Effort:** 1

## Goal

The owner sees an unclear outcome and may ask again, which needs a new approval.

## Links

- Parent epic [022 — Settle an unclear outcome](022-settle-an-unclear-outcome.md).
- Depends on [117](117-show-expired-requests.md), [122](122-mark-a-send-with-an-unknown-outcome-and-never-repeat-it.md).
- Requirements: [L2](../specs/L2.md) L2-038 AC3, AC4.
- Design: [design: actions/execute-actions](../detailed-designs/actions/execute-actions/README.md).
- Mocks: [approvals/outcome-unclear](../mocks/pages/approvals/outcome-unclear.html), [dialog retry-send/default](../mocks/dialogs/retry-send/default.html), [dialog retry-send/busy](../mocks/dialogs/retry-send/busy.html), [dialog retry-send/failed](../mocks/dialogs/retry-send/failed.html).

## Files likely to change

- `src/TuttiBot.Host/Features/Approvals/ApprovalEndpoints.cs`
- `src/TuttiBot.Application/Actions/ApprovalService.cs`
- `src/tutti-bot-web/projects/app/src/app/features/approvals/approval-detail/approval-detail.ts`
- `src/tutti-bot-web/projects/app/src/app/features/approvals/approval-detail/approval-detail.html`
- `src/tutti-bot-web/projects/app/src/app/features/approvals/approval-detail/approval-detail.scss`
- `src/tutti-bot-web/projects/app/src/app/features/approvals/send-again-dialog/send-again-dialog.ts` (new)
- `src/tutti-bot-web/projects/app/src/app/features/approvals/send-again-dialog/send-again-dialog.html` (new)
- `src/tutti-bot-web/projects/app/src/app/features/approvals/send-again-dialog/send-again-dialog.scss` (new)
- `tests/e2e/pages/approvals-page.ts`
- `tests/TuttiBot.Host.Tests/SendAgainTests.cs` (new)
- `tests/e2e/journeys/unclear.spec.ts` (new)

## Acceptance test to write first

- File: `tests/TuttiBot.Host.Tests/SendAgainTests.cs`
- Test: `Trying_again_makes_a_new_action_that_waits`
- Expected failure before the change: there is no route.

## Cases

- Page objects: `approvals-page.ts`.
- Success: `ApprovalsPage.tryAgain()` creates a new request.
- Failure: Cancelling sends nothing.
- Recovery: A failed request can be tried again without a duplicate.

## Acceptance criteria

- [x] The test above was seen to fail for that reason and now passes.
- [x] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [x] L2-038 AC3: Given the owner chooses to try again, when confirmed, then a new action and approval are required.
- [x] L2-038 AC4: The screens this item changes are usable at 360, 576, 768, 992 and 1200 px, with no sideways scroll or clipped control.
- [x] The screen matches the named mock states and passes the accessibility check in both themes.
- [x] `npm ci` and `npm test` pass (run where IPv6 is absent, so the two IPv6 cases of `StartFailureTests` could not run).
- [x] The change is UTF-8 text, tests included, with no binary file. It is 45 KiB: it was committed directly, so the 24 KiB limit for patches passed between jobs was not needed.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
