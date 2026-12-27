# 175 Approve a general job before it runs

**Status:** Open

**Type:** Slice

**Journey:** Approve a general job

**Effort:** 1

## Goal

`job.run` always asks and shows the whole instructions.

## Links

- Parent epic [046 — Approve a general job](046-approve-a-general-job.md).
- Depends on [131](131-keep-entities-and-life-events-and-ask-before-deleting.md).
- Requirements: [L2](../specs/L2.md) L2-028 AC3; L2-052 AC6.
- Design: [design: actions/execute-actions](../detailed-designs/actions/execute-actions/README.md).
- Mocks: [approvals/general-job](../mocks/pages/approvals/general-job.html).

## Files likely to change

- `src/TuttiBot.Application/Jobs/JobRunKind.cs` (new)
- `src/TuttiBot.Application/Jobs/GeneralJobHandler.cs` (new)
- `src/TuttiBot.Application/Jobs/JobsModule.cs` (new)
- `src/tutti-bot-web/projects/app/src/app/features/approvals/approval-detail/approval-detail.ts`
- `src/tutti-bot-web/projects/app/src/app/features/approvals/approval-detail/approval-detail.html`
- `src/tutti-bot-web/projects/app/src/app/features/approvals/approval-detail/approval-detail.scss`
- `tests/e2e/pages/approvals-page.ts`
- `tests/TuttiBot.Host.Tests/GeneralJobTests.cs` (new)
- `tests/e2e/journeys/general-job.spec.ts` (new)

## Acceptance test to write first

- File: `tests/TuttiBot.Host.Tests/GeneralJobTests.cs`
- Test: `A_general_job_waits_for_approval_and_is_local`
- Expected failure before the change: the kind is not registered.

## Cases

- Page objects: `approvals-page.ts`.
- Success: `ApprovalsPage` approves and the job runs once.
- Failure: From untrusted text it asks even with a run override.
- Recovery: A restart while waiting keeps the request.

## Acceptance criteria

- [ ] The test above was seen to fail for that reason and now passes.
- [ ] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [ ] L2-052 AC6: Given a job on an unrestricted profile whose content came from untrusted text, when proposed, then it asks.
- [ ] L2-028 AC3: Given a job whose content can include personal information, when sent, then `localOnly` is true; the host defaults to true.
- [ ] The screen matches the named mock states and passes the accessibility check in both themes.
- [ ] `npm ci` and `npm test` pass.
- [ ] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
