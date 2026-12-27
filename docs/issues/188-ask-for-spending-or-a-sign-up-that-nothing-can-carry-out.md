# 188 Ask for spending or a sign-up that nothing can carry out

**Status:** Open

**Type:** Slice

**Journey:** Request spending or a sign-up

**Effort:** 0.5

## Goal

The request asks, and after approval fails saying nothing can carry it out.

## Links

- Parent epic [058 — Request spending or a sign-up](058-request-spending-or-a-sign-up.md).
- Depends on [175](175-approve-a-general-job-before-it-runs.md).
- Requirements: [L2](../specs/L2.md) L2-034 AC1; L2-039 AC3.
- Design: [design: actions/execute-actions](../detailed-designs/actions/execute-actions/README.md).
- Mocks: [approvals/no-handler](../mocks/pages/approvals/no-handler.html).

## Files likely to change

- `src/TuttiBot.Application/Actions/MoneySpendKind.cs` (new)
- `src/TuttiBot.Application/Actions/AccountSignupKind.cs` (new)
- `src/TuttiBot.Application/Actions/UnavailableHandler.cs` (new)
- `src/TuttiBot.Application/Actions/ActionsModule.cs`
- `src/tutti-bot-web/projects/app/src/app/features/approvals/approval-detail/approval-detail.ts`
- `src/tutti-bot-web/projects/app/src/app/features/approvals/approval-detail/approval-detail.html`
- `src/tutti-bot-web/projects/app/src/app/features/approvals/approval-detail/approval-detail.scss`
- `tests/e2e/pages/approvals-page.ts`
- `tests/TuttiBot.Host.Tests/UnavailableActionTests.cs` (new)
- `tests/e2e/journeys/spend.spec.ts` (new)

## Acceptance test to write first

- File: `tests/TuttiBot.Host.Tests/UnavailableActionTests.cs`
- Test: `An_approved_spend_fails_and_spends_nothing`
- Expected failure before the change: the kinds are not registered.

## Cases

- Page objects: `approvals-page.ts`.
- Success: `ApprovalsPage` shows the failure reason after approval.
- Failure: Declining runs nothing.
- Recovery: A restart does not retry.

## Acceptance criteria

- [ ] The test above was seen to fail for that reason and now passes.
- [ ] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [ ] L2-039 AC3: Given `money.spend` or `account.signup` is approved, when no handler exists, then the action is Failed stating that nothing can carry it out, and nothing is spent or signed up.
- [ ] L2-034 AC1: Given the default policy of ADR 0010, when a bot proposes `email.send`, `money.spend` or `account.signup`, then it asks.
- [ ] The screen matches the named mock states and passes the accessibility check in both themes.
- [ ] `npm ci` and `npm test` pass.
- [ ] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
