# 181 Settle a job send whose outcome is unknown

**Status:** Open

**Type:** Slice

**Journey:** Resolve an uncertain job send

**Effort:** 1

## Goal

An old unknown send is searched for, adopted, or put to the owner, never sent twice.

## Links

- Parent epic [052 — Resolve an uncertain job send](052-resolve-an-uncertain-job-send.md).
- Depends on [124](124-ride-out-a-tutti-outage.md), [139](139-cancel-a-job.md).
- Requirements: [L2](../specs/L2.md) L2-029 AC2, AC3, AC4.
- Design: [design: engine/send-jobs](../detailed-designs/engine/send-jobs/README.md), [ADR 0006](../adr/0006-job-creation-without-duplicates.md).
- Mocks: [jobs/unknown-send](../mocks/pages/jobs/unknown-send.html).

## Files likely to change

- `src/TuttiBot.Application/Engine/UnknownSendResolver.cs` (new)
- `src/TuttiBot.Application/Engine/EngineSender.cs`
- `src/TuttiBot.Host/Features/Jobs/UnknownSendEndpoints.cs` (new)
- `src/tutti-bot-web/projects/app/src/app/features/jobs/jobs-page/jobs-page.ts`
- `src/tutti-bot-web/projects/app/src/app/features/jobs/jobs-page/jobs-page.html`
- `src/tutti-bot-web/projects/app/src/app/features/jobs/jobs-page/jobs-page.scss`
- `src/tutti-bot-web/projects/app/src/app/features/jobs/unknown-send/unknown-send.ts` (new)
- `src/tutti-bot-web/projects/app/src/app/features/jobs/unknown-send/unknown-send.html` (new)
- `src/tutti-bot-web/projects/app/src/app/features/jobs/unknown-send/unknown-send.scss` (new)
- `tests/e2e/pages/jobs-page.ts`
- `tests/TuttiBot.Host.Tests/UnknownSendTests.cs` (new)
- `tests/e2e/journeys/unknown-send.spec.ts` (new)

## Acceptance test to write first

- File: `tests/TuttiBot.Host.Tests/UnknownSendTests.cs`
- Test: `An_old_unknown_send_adopts_the_job_with_its_id`
- Expected failure before the change: it is re-sent.

## Cases

- Page objects: `jobs-page.ts`.
- Success: A match found by engine request ID is adopted.
- Failure: With the job list unreadable nothing is sent; after 7 days the owner is asked.
- Recovery: `JobsPage.sendAgain()` or `drop()` settles it once.

## Acceptance criteria

- [ ] The test above was seen to fail for that reason and now passes.
- [ ] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [ ] L2-029 AC2: Given an unknown send older than the key period, when the host retries, then it first searches its jobs for the engine request ID and adopts a match.
- [ ] L2-029 AC3: Given the job list cannot be read, when a retry is due, then nothing is sent.
- [ ] L2-029 AC4: Given an unknown send older than 7 days with no match, when a retry is due, then the owner is asked first.
- [ ] The screen matches the named mock states and passes the accessibility check in both themes.
- [ ] `npm ci` and `npm test` pass.
- [ ] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
