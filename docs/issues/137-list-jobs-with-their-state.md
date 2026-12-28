# 137 List jobs with their state

**Status:** Completed

**Type:** Slice

**Journey:** Follow and cancel jobs

**Effort:** 1

## Goal

The Jobs screen lists jobs and updates live.

## Links

- Parent epic [027 — Follow and cancel jobs](027-follow-and-cancel-jobs.md).
- Depends on [084](084-follow-job-status-live.md).
- Requirements: [L2](../specs/L2.md) L2-030 AC7.
- Design: [design: engine/follow-jobs](../detailed-designs/engine/follow-jobs/README.md), [design system: table](../design-system/components/table.html), [design system: status label](../design-system/components/status-label.html).
- Mocks: [jobs/default](../mocks/pages/jobs/default.html), [jobs/loading](../mocks/pages/jobs/loading.html), [jobs/empty](../mocks/pages/jobs/empty.html), [jobs/error](../mocks/pages/jobs/error.html), [jobs/offline](../mocks/pages/jobs/offline.html), [jobs/focus](../mocks/pages/jobs/focus.html), [jobs/list-unreadable](../mocks/pages/jobs/list-unreadable.html), [jobs/too-large](../mocks/pages/jobs/too-large.html).

## Files likely to change

- `src/TuttiBot.Host/Features/Jobs/JobEndpoints.cs` (new)
- `src/tutti-bot-web/projects/app/src/app/features/jobs/jobs-page/jobs-page.ts`
- `src/tutti-bot-web/projects/app/src/app/features/jobs/jobs-page/jobs-page.html`
- `src/tutti-bot-web/projects/app/src/app/features/jobs/jobs-page/jobs-page.scss`
- `src/tutti-bot-web/projects/app/src/app/features/jobs/jobs-api.ts` (new)
- `src/tutti-bot-web/projects/app/src/app/features/jobs/jobs.routes.ts`
- `tests/e2e/pages/jobs-page.ts` (new)
- `tests/e2e/journeys/jobs.spec.ts` (new)

## Acceptance test to write first

- File: `tests/e2e/journeys/jobs.spec.ts`
- Test: `a running job changes to done without a reload at every width`
- Expected failure before the change: the screen says "Not built yet".

## Cases

- Page objects: `jobs-page.ts`.
- Success: `JobsPage` shows state, reason and time.
- Failure: A failed load offers Try again.
- Recovery: After reconnect the list is current.

## Acceptance criteria

- [x] The test above was seen to fail for that reason and now passes.
- [x] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [x] L2-030 AC7: The screens this item changes are usable at 360, 576, 768, 992 and 1200 px, with no sideways scroll or clipped control.
- [x] The screen matches the named mock states and passes the accessibility check in both themes.
- [x] `npm ci` and `npm test` pass (run where IPv6 is absent, so the two IPv6 cases of `StartFailureTests` could not run).
- [x] The change is UTF-8 text, tests included, with no binary file. It is 37 KiB: it was committed directly, so the 24 KiB limit for patches passed between jobs was not needed.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
