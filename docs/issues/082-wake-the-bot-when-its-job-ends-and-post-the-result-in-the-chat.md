# 082 Wake the bot when its job ends and post the result in the chat

**Status:** Completed

**Type:** Slice

**Journey:** Get a job's result

**Effort:** 1

## Goal

A finished, failed or cancelled job wakes its bot once, and the bot reports in the chat that asked.

## Links

- Parent epic [004 — Get a job's result](004-get-a-jobs-result.md).
- Depends on [067](067-run-research-the-bot-proposes-as-a-restricted-tutti-job.md), [080](080-ask-for-progress-with-one-button.md), [081](081-run-heartbeat-checks-silent-when-nothing-changed.md).
- Requirements: [L2](../specs/L2.md) L2-005 AC1; L2-014 AC2.
- Design: [design: wake-cycle/detect-changes](../detailed-designs/wake-cycle/detect-changes/README.md), [design: engine/follow-jobs](../detailed-designs/engine/follow-jobs/README.md).
- Mocks: [chat/default](../mocks/pages/chat/default.html), [notice jobs-toast/success](../mocks/notifications/jobs-toast/success.html), [notice toast/reply](../mocks/notifications/toast/reply.html).

## Files likely to change

- `src/TuttiBot.Application/Changes/JobEndedCheck.cs` (new)
- `src/TuttiBot.Application/Changes/ChangesModule.cs`
- `src/TuttiBot.Application/Research/ResearchResultHandler.cs`
- `src/TuttiBot.Application/Think/ChangesSection.cs` (new)
- `tests/TuttiBot.Host.Tests/JobEndedTests.cs` (new)
- `tests/e2e/journeys/job-result.spec.ts` (new)
- `tests/e2e/pages/chat-page.ts`

## Acceptance test to write first

- File: `tests/TuttiBot.Host.Tests/JobEndedTests.cs`
- Test: `An_ended_job_is_one_change_and_the_reply_lands_in_its_chat`
- Expected failure before the change: an ended action job raises no wake-up.

## Cases

- Page objects: `chat-page.ts`.
- Success: `ChatPage` shows the bot's report of the research result in the chat that asked.
- Failure: A failed job is reported with Tutti's reason; thinking jobs raise no wake-up.
- Recovery: A job that ended while the host was stopped is reported once after start.

## Acceptance criteria

- [x] The test above was seen to fail for that reason and now passes.
- [x] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [x] L2-005 AC1: Given a tracked job reaches Succeeded, Failed or Cancelled, when the check runs, then one change names the job and its result, once.
- [x] L2-014 AC2: Given a job was started from a chat, when its result arrives, then the result is posted in that chat.
- [x] The screen matches the named mock states and passes the accessibility check in both themes.
- [x] `npm ci` and `npm test` pass (run where IPv6 is absent, so the two IPv6 cases of `StartFailureTests` could not run).
- [x] The change is UTF-8 text, tests included, with no binary file. It is 47 KiB: it was committed directly, so the 24 KiB limit for patches passed between jobs was not needed.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
