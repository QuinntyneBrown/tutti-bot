# 138 Open a job's detail

**Status:** Open

**Type:** Slice

**Journey:** Follow and cancel jobs

**Effort:** 0.5

## Goal

A job's waiting reason and output are shown in a drawer.

## Links

- Parent epic [027 — Follow and cancel jobs](027-follow-and-cancel-jobs.md).
- Depends on [137](137-list-jobs-with-their-state.md).
- Requirements: [L2](../specs/L2.md) L2-030 AC7.
- Design: [design: engine/follow-jobs](../detailed-designs/engine/follow-jobs/README.md), [design system: drawer](../design-system/components/drawer.html).
- Mocks: [dialog job-drawer/default](../mocks/dialogs/job-drawer/default.html), [dialog job-drawer/output](../mocks/dialogs/job-drawer/output.html), [dialog job-drawer/schema-failed](../mocks/dialogs/job-drawer/schema-failed.html).

## Files likely to change

- `src/TuttiBot.Host/Features/Jobs/JobEndpoints.cs`
- `src/tutti-bot-web/projects/app/src/app/features/jobs/jobs-page/jobs-page.ts`
- `src/tutti-bot-web/projects/app/src/app/features/jobs/jobs-page/jobs-page.html`
- `src/tutti-bot-web/projects/app/src/app/features/jobs/jobs-page/jobs-page.scss`
- `src/tutti-bot-web/projects/app/src/app/features/jobs/job-drawer/job-drawer.ts` (new)
- `src/tutti-bot-web/projects/app/src/app/features/jobs/job-drawer/job-drawer.html` (new)
- `src/tutti-bot-web/projects/app/src/app/features/jobs/job-drawer/job-drawer.scss` (new)
- `src/tutti-bot-web/projects/app/src/app/features/jobs/jobs-api.ts`
- `tests/e2e/pages/jobs-page.ts`
- `tests/e2e/journeys/job-detail.spec.ts` (new)

## Acceptance test to write first

- File: `tests/e2e/journeys/job-detail.spec.ts`
- Test: `opening a job shows its output as text`
- Expected failure before the change: rows do not open.

## Cases

- Page objects: `jobs-page.ts`.
- Success: `JobsPage.open()` shows detail.
- Failure: Output holding markup is shown as text.
- Recovery: A failed load can be tried again.

## Acceptance criteria

- [ ] The test above was seen to fail for that reason and now passes.
- [ ] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [ ] L2-030 AC7: The screens this item changes are usable at 360, 576, 768, 992 and 1200 px, with no sideways scroll or clipped control.
- [ ] The screen matches the named mock states and passes the accessibility check in both themes.
- [ ] `npm ci` and `npm test` pass.
- [ ] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
