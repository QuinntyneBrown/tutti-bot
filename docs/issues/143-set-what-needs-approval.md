# 143 Set what needs approval

**Status:** Open

**Type:** Slice

**Journey:** Set what needs approval

**Effort:** 1

## Goal

The owner changes a bot's policy per kind.

## Links

- Parent epic [030 — Set what needs approval](030-set-what-needs-approval.md).
- Depends on [074](074-decide-run-or-ask-by-policy-and-keep-action-states.md).
- Requirements: [L2](../specs/L2.md) L2-034 AC5.
- Design: [design: actions/gate-and-approve](../detailed-designs/actions/gate-and-approve/README.md), [design system: table](../design-system/components/table.html).
- Mocks: [policy/default](../mocks/pages/policy/default.html), [policy/loading](../mocks/pages/policy/loading.html), [policy/error](../mocks/pages/policy/error.html), [policy/invalid](../mocks/pages/policy/invalid.html), [policy/saving](../mocks/pages/policy/saving.html), [policy/save-failed](../mocks/pages/policy/save-failed.html), [policy/override](../mocks/pages/policy/override.html), [policy/override-run](../mocks/pages/policy/override-run.html), [policy/offline](../mocks/pages/policy/offline.html), [policy/focus](../mocks/pages/policy/focus.html), [notice policy-toast/success](../mocks/notifications/policy-toast/success.html).

## Files likely to change

- `src/TuttiBot.Host/Features/Policy/PolicyEndpoints.cs` (new)
- `src/TuttiBot.Application/Actions/PolicyService.cs` (new)
- `src/TuttiBot.Infrastructure/Data/SqlitePolicyStore.cs`
- `src/tutti-bot-web/projects/app/src/app/features/policy/policy-page/policy-page.ts`
- `src/tutti-bot-web/projects/app/src/app/features/policy/policy-page/policy-page.html`
- `src/tutti-bot-web/projects/app/src/app/features/policy/policy-page/policy-page.scss`
- `src/tutti-bot-web/projects/app/src/app/features/policy/policy-api.ts` (new)
- `tests/e2e/pages/policy-page.ts` (new)
- `tests/TuttiBot.Host.Tests/PolicyApiTests.cs` (new)
- `tests/e2e/journeys/policy.spec.ts` (new)

## Acceptance test to write first

- File: `tests/TuttiBot.Host.Tests/PolicyApiTests.cs`
- Test: `An_override_changes_only_that_bot`
- Expected failure before the change: there is no route.

## Cases

- Page objects: `policy-page.ts`.
- Success: `PolicyPage.set()` persists and the next proposal follows it.
- Failure: An unknown kind or value is refused.
- Recovery: A failed save keeps the choice.

## Acceptance criteria

- [ ] The test above was seen to fail for that reason and now passes.
- [ ] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [ ] L2-034 AC5: The screens this item changes are usable at 360, 576, 768, 992 and 1200 px, with no sideways scroll or clipped control.
- [ ] The screen matches the named mock states and passes the accessibility check in both themes.
- [ ] `npm ci` and `npm test` pass.
- [ ] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
