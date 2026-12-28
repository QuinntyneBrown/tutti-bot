# 136 Set steps, daily calls and approval lifetime for a bot

**Status:** Completed

**Type:** Slice

**Journey:** Set research times, folders and limits

**Effort:** 1

## Goal

The Limits screen saves each bot's limits within their ranges.

## Links

- Parent epic [026 — Set research times, folders and limits](026-set-research-times-folders-and-limits.md).
- Depends on [097](097-edit-a-bots-name-purpose-and-agents-file.md), [134](134-choose-watched-folders.md).
- Requirements: [L2](../specs/L2.md) L2-011 AC2, AC4; L2-012 AC5; L2-037 AC4.
- Design: [design: wake-cycle/think](../detailed-designs/wake-cycle/think/README.md), [design: bots/manage-bots](../detailed-designs/bots/manage-bots/README.md), [ADR 0023](../adr/0023-choices-the-delivery-plan-makes.md).
- Mocks: [limits/default](../mocks/pages/limits/default.html), [limits/loading](../mocks/pages/limits/loading.html), [limits/error](../mocks/pages/limits/error.html), [limits/invalid](../mocks/pages/limits/invalid.html), [limits/saving](../mocks/pages/limits/saving.html), [limits/save-failed](../mocks/pages/limits/save-failed.html), [limits/offline](../mocks/pages/limits/offline.html), [limits/focus](../mocks/pages/limits/focus.html), [limits/at-limit](../mocks/pages/limits/at-limit.html), [notice limits-toast/success](../mocks/notifications/limits-toast/success.html).

## Files likely to change

- `src/TuttiBot.Host/Features/Limits/LimitsEndpoints.cs` (new)
- `src/TuttiBot.Domain/Bots/BotLimits.cs`
- `src/TuttiBot.Application/Bots/BotService.cs`
- `src/TuttiBot.Infrastructure/Data/SqliteBotStore.cs`
- `src/TuttiBot.Infrastructure/Data/Migrations/ (a new migration)`
- `src/tutti-bot-web/projects/app/src/app/features/limits/limits-page/limits-page.ts`
- `src/tutti-bot-web/projects/app/src/app/features/limits/limits-page/limits-page.html`
- `src/tutti-bot-web/projects/app/src/app/features/limits/limits-page/limits-page.scss`
- `src/tutti-bot-web/projects/app/src/app/features/limits/limits-form/limits-form.ts` (new)
- `src/tutti-bot-web/projects/app/src/app/features/limits/limits-form/limits-form.html` (new)
- `src/tutti-bot-web/projects/app/src/app/features/limits/limits-form/limits-form.scss` (new)
- `src/tutti-bot-web/projects/app/src/app/features/limits/limits-api.ts` (new)
- `tests/e2e/pages/limits-page.ts`
- `tests/TuttiBot.Host.Tests/LimitsTests.cs` (new)
- `tests/e2e/journeys/limits.spec.ts` (new)

## Acceptance test to write first

- File: `tests/TuttiBot.Host.Tests/LimitsTests.cs`
- Test: `A_step_limit_outside_1_to_20_is_refused`
- Expected failure before the change: there is no limits route.

## Cases

- Page objects: `limits-page.ts`.
- Success: `LimitsPage.save()` persists and the next wake-up uses the values.
- Failure: Out-of-range values are refused with the range.
- Recovery: A failed save keeps the form.

## Acceptance criteria

- [x] The test above was seen to fail for that reason and now passes.
- [x] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [x] L2-011 AC2: Given the owner enters a limit outside 1 to 20, when saving, then the value is rejected.
- [x] L2-011 AC4: The screens this item changes are usable at 360, 576, 768, 992 and 1200 px, with no sideways scroll or clipped control.
- [x] L2-012 AC5: The screens this item changes are usable at 360, 576, 768, 992 and 1200 px, with no sideways scroll or clipped control.
- [x] L2-037 AC4: Given a lifetime outside 1 to 168 hours, when saved, then it is rejected.
- [x] The screen matches the named mock states and passes the accessibility check in both themes.
- [x] `npm ci` and `npm test` pass (run where IPv6 is absent, so the two IPv6 cases of `StartFailureTests` could not run).
- [x] The change is UTF-8 text, tests included, with no binary file. It is 54 KiB: it was committed directly, so the 24 KiB limit for patches passed between jobs was not needed.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
