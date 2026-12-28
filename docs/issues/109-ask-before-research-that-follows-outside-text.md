# 109 Ask before research that follows outside text

**Status:** Completed

**Type:** Slice

**Journey:** Withstand hostile content

**Effort:** 0.5

## Goal

Research proposed after reading outside text asks and shows the whole question.

## Links

- Parent epic [014 — Withstand hostile content](014-withstand-hostile-content.md).
- Depends on [101](101-ask-before-a-bot-changes-a-goal.md), [108](108-make-tainted-outside-actions-ask.md).
- Requirements: [L2](../specs/L2.md) L2-052 AC2.
- Design: [design: actions/contain-untrusted-content](../detailed-designs/actions/contain-untrusted-content/README.md).
- Mocks: [approvals/research](../mocks/pages/approvals/research.html).

## Files likely to change

- `src/TuttiBot.Application/Research/ResearchRunKind.cs`
- `src/TuttiBot.Application/Actions/TaintRule.cs`
- `src/tutti-bot-web/projects/app/src/app/features/approvals/approval-detail/approval-detail.ts`
- `src/tutti-bot-web/projects/app/src/app/features/approvals/approval-detail/approval-detail.html`
- `src/tutti-bot-web/projects/app/src/app/features/approvals/approval-detail/approval-detail.scss`
- `tests/e2e/pages/approvals-page.ts`
- `tests/TuttiBot.Host.Tests/TaintedResearchTests.cs` (new)
- `tests/e2e/journeys/tainted-research.spec.ts` (new)

## Acceptance test to write first

- File: `tests/TuttiBot.Host.Tests/TaintedResearchTests.cs`
- Test: `Research_after_outside_text_waits_with_the_whole_question`
- Expected failure before the change: it runs at once.

## Cases

- Page objects: `approvals-page.ts`.
- Success: `ApprovalsPage` shows the full question; approving sends the job once.
- Failure: Declining sends no job.
- Recovery: A restart while waiting keeps the request.

## Acceptance criteria

- [x] The test above was seen to fail for that reason and now passes.
- [x] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [x] L2-052 AC2: Given `research.run` is proposed in a wake-up that held untrusted text, when gated, then it asks and shows the whole question.
- [x] The screen matches the named mock states and passes the accessibility check in both themes.
- [x] `npm ci` and `npm test` pass (run where IPv6 is absent, so the two IPv6 cases of `StartFailureTests` could not run).
- [x] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
