# 102 Research at set times

**Status:** Completed

**Type:** Slice

**Journey:** Get research at set times

**Effort:** 1

## Goal

A bot researches at its times in the computer's time zone and reports the findings.

## Links

- Parent epic [012 — Get research at set times](012-get-research-at-set-times.md).
- Depends on [067](067-run-research-the-bot-proposes-as-a-restricted-tutti-job.md), [081](081-run-heartbeat-checks-silent-when-nothing-changed.md).
- Requirements: [L2](../specs/L2.md) L2-008 AC1, AC2, AC3, AC4, AC5; L2-061 AC3.
- Design: [design: wake-cycle/detect-changes](../detailed-designs/wake-cycle/detect-changes/README.md), [design: actions/execute-actions](../detailed-designs/actions/execute-actions/README.md).
- Mocks: [limits/default](../mocks/pages/limits/default.html), [limits/loading](../mocks/pages/limits/loading.html), [limits/error](../mocks/pages/limits/error.html), [limits/no-times](../mocks/pages/limits/no-times.html), [limits/saving](../mocks/pages/limits/saving.html), [limits/save-failed](../mocks/pages/limits/save-failed.html), [chat/default](../mocks/pages/chat/default.html).

## Files likely to change

- `src/TuttiBot.Application/Research/ResearchSchedule.cs` (new)
- `src/TuttiBot.Application/Research/ResearchTimeCheck.cs` (new)
- `src/TuttiBot.Application/Research/ResearchModule.cs`
- `src/TuttiBot.Host/Background/ResearchScheduler.cs` (new)
- `src/TuttiBot.Host/Background/ResearchSchedulerModule.cs` (new)
- `src/TuttiBot.Host/Features/Limits/ResearchTimeEndpoints.cs` (new)
- `src/tutti-bot-web/projects/app/src/app/features/limits/limits-page/limits-page.ts`
- `src/tutti-bot-web/projects/app/src/app/features/limits/limits-page/limits-page.html`
- `src/tutti-bot-web/projects/app/src/app/features/limits/limits-page/limits-page.scss`
- `src/tutti-bot-web/projects/app/src/app/features/limits/research-times/research-times.ts` (new)
- `src/tutti-bot-web/projects/app/src/app/features/limits/research-times/research-times.html` (new)
- `src/tutti-bot-web/projects/app/src/app/features/limits/research-times/research-times.scss` (new)
- `src/tutti-bot-web/projects/app/src/app/features/limits/research-times-api.ts` (new)
- `tests/e2e/pages/limits-page.ts` (new)
- `tests/TuttiBot.Host.Tests/ResearchTimesTests.cs` (new)
- `tests/e2e/journeys/research-times.spec.ts` (new)

## Acceptance test to write first

- File: `tests/TuttiBot.Host.Tests/ResearchTimesTests.cs`
- Test: `A_research_time_wakes_the_bot_once_across_a_clock_change`
- Expected failure before the change: no scheduler exists.

## Cases

- Page objects: `limits-page.ts`.
- Success: `LimitsPage.addResearchTime()` then the fake clock reaches it and the chat shows findings with a time.
- Failure: A time skipped or repeated by daylight saving runs once.
- Recovery: Times missed while stopped run once after start, not once each.

## Acceptance criteria

- [x] The test above was seen to fail for that reason and now passes.
- [x] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [x] L2-008 AC1: Given a research time of 08:00 and no local change, when 08:00 local time arrives, then one wake-up is created.
- [x] L2-008 AC2: Given the host was stopped over one or more research times, when it starts, then one wake-up is created for them.
- [x] L2-008 AC3: Given a clock change that skips or repeats a research time, when that day runs, then the time runs exactly once.
- [x] L2-008 AC4: Given no research times, when a day passes with no change, then no wake-up occurs.
- [x] L2-008 AC5: The screens this item changes are usable at 360, 576, 768, 992 and 1200 px, with no sideways scroll or clipped control.
- [x] L2-061 AC3: Given a timer or research time passed while stopped, when started, then it runs once.
- [x] The screen matches the named mock states and passes the accessibility check in both themes.
- [x] `npm ci` and `npm test` pass (run where IPv6 is absent, so the two IPv6 cases of `StartFailureTests` could not run).
- [x] The change is UTF-8 text, tests included, with no binary file. It is 46 KiB: it was committed directly, so the 24 KiB limit for patches passed between jobs was not needed.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
