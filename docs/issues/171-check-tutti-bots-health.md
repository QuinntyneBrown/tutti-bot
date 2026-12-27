# 171 Check Tutti Bot's health

**Status:** Open

**Type:** Slice

**Journey:** Check Tutti Bot's health

**Effort:** 1

## Goal

The Health screen shows each dependency and the reply delay figures.

## Links

- Parent epic [044 — Check Tutti Bot's health](044-check-tutti-bots-health.md).
- Depends on [071](071-record-how-long-each-chat-reply-takes.md).
- Requirements: [L2](../specs/L2.md) L2-070 AC3, AC4, AC5; L2-075 AC1, AC4.
- Design: [design: platform/recovery](../detailed-designs/platform/recovery/README.md), [design system: status label](../design-system/components/status-label.html).
- Mocks: [health/default](../mocks/pages/health/default.html), [health/loading](../mocks/pages/health/loading.html), [health/error](../mocks/pages/health/error.html), [health/offline](../mocks/pages/health/offline.html), [health/focus](../mocks/pages/health/focus.html), [health/checking](../mocks/pages/health/checking.html), [health/delay-slow](../mocks/pages/health/delay-slow.html), [health/delay-unmeasured](../mocks/pages/health/delay-unmeasured.html), [health/profile-missing](../mocks/pages/health/profile-missing.html), [health/tutti-stopped](../mocks/pages/health/tutti-stopped.html).

## Files likely to change

- `src/TuttiBot.Host/Features/Health/HealthEndpoints.cs`
- `src/TuttiBot.Host/Features/Health/SmtpHealth.cs` (new)
- `src/tutti-bot-web/projects/app/src/app/features/health/health-page/health-page.ts`
- `src/tutti-bot-web/projects/app/src/app/features/health/health-page/health-page.html`
- `src/tutti-bot-web/projects/app/src/app/features/health/health-page/health-page.scss`
- `src/tutti-bot-web/projects/app/src/app/features/health/latency-panel/latency-panel.ts` (new)
- `src/tutti-bot-web/projects/app/src/app/features/health/latency-panel/latency-panel.html` (new)
- `src/tutti-bot-web/projects/app/src/app/features/health/latency-panel/latency-panel.scss` (new)
- `src/tutti-bot-web/projects/app/src/app/features/health/health-api.ts` (new)
- `src/tutti-bot-web/projects/app/src/app/features/health/health.routes.ts`
- `tests/e2e/pages/health-page.ts` (new)
- `tests/e2e/journeys/health.spec.ts` (new)

## Acceptance test to write first

- File: `tests/e2e/journeys/health.spec.ts`
- Test: `each dependency shows its state and check time, and delay says unmeasured`
- Expected failure before the change: the screen says "Not built yet".

## Cases

- Page objects: `health-page.ts`.
- Success: `HealthPage` shows states and median and 95th percentile.
- Failure: With no real measurement it says "unmeasured".
- Recovery: A failed load offers Try again.

## Acceptance criteria

- [ ] The test above was seen to fail for that reason and now passes.
- [ ] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [ ] L2-075 AC1: Given each dependency is up or down, when the health screen is opened, then its state and last check time are shown.
- [ ] L2-075 AC4: The screens this item changes are usable at 360, 576, 768, 992 and 1200 px, with no sideways scroll or clipped control.
- [ ] L2-070 AC3: Given recorded replies, when the owner opens diagnostics, then median and 95th percentile are shown against the targets of 20 s and 60 s.
- [ ] L2-070 AC4: Given no real Tutti measurement exists, when results are reported, then the delay is stated as unmeasured.
- [ ] L2-070 AC5: The screens this item changes are usable at 360, 576, 768, 992 and 1200 px, with no sideways scroll or clipped control.
- [ ] The screen matches the named mock states and passes the accessibility check in both themes.
- [ ] `npm ci` and `npm test` pass.
- [ ] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
