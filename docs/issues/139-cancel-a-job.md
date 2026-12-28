# 139 Cancel a job

**Status:** Completed

**Type:** Slice

**Journey:** Follow and cancel jobs

**Effort:** 0.5

## Goal

The owner cancels a job after confirming and sees it Cancelled when Tutti says so.

## Links

- Parent epic [027 — Follow and cancel jobs](027-follow-and-cancel-jobs.md).
- Depends on [138](138-open-a-jobs-detail.md).
- Requirements: [L2](../specs/L2.md) L2-030 AC5.
- Design: [design: engine/follow-jobs](../detailed-designs/engine/follow-jobs/README.md).
- Mocks: [dialog cancel-job/default](../mocks/dialogs/cancel-job/default.html), [dialog cancel-job/failed](../mocks/dialogs/cancel-job/failed.html), [dialog job-drawer/busy](../mocks/dialogs/job-drawer/busy.html), [notice jobs-toast/info](../mocks/notifications/jobs-toast/info.html).

## Files likely to change

- `src/TuttiBot.Host/Features/Jobs/JobEndpoints.cs`
- `src/tutti-bot-web/projects/app/src/app/features/jobs/jobs-page/jobs-page.ts`
- `src/tutti-bot-web/projects/app/src/app/features/jobs/jobs-page/jobs-page.html`
- `src/tutti-bot-web/projects/app/src/app/features/jobs/jobs-page/jobs-page.scss`
- `src/tutti-bot-web/projects/app/src/app/features/jobs/cancel-job-dialog/cancel-job-dialog.ts` (new)
- `src/tutti-bot-web/projects/app/src/app/features/jobs/cancel-job-dialog/cancel-job-dialog.html` (new)
- `src/tutti-bot-web/projects/app/src/app/features/jobs/cancel-job-dialog/cancel-job-dialog.scss` (new)
- `src/tutti-bot-web/projects/app/src/app/features/jobs/jobs-api.ts`
- `tests/e2e/pages/jobs-page.ts`
- `tests/TuttiBot.Host.Tests/CancelTests.cs` (new)
- `tests/e2e/journeys/cancel.spec.ts` (new)

## Acceptance test to write first

- File: `tests/TuttiBot.Host.Tests/CancelTests.cs`
- Test: `Cancel_calls_the_route_and_waits_for_Tutti`
- Expected failure before the change: there is no route.

## Cases

- Page objects: `jobs-page.ts`.
- Success: `JobsPage.cancel()` leads to Cancelled.
- Failure: Keeping the job changes nothing.
- Recovery: A failed cancel can be tried again.

## Acceptance criteria

- [x] The test above was seen to fail for that reason and now passes.
- [x] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [x] L2-030 AC5: Given the owner cancels a job in the UI, when confirmed, then the host calls the cancel route and shows Cancelled when Tutti reports it.
- [x] The screen matches the named mock states and passes the accessibility check in both themes.
- [x] `npm ci` and `npm test` pass (run where IPv6 is absent, so the two IPv6 cases of `StartFailureTests` could not run).
- [x] The change is UTF-8 text, tests included, with no binary file. It is 34 KiB: it was committed directly, so the 24 KiB limit for patches passed between jobs was not needed.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
