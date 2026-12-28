# 091 Connect to Tutti on the setup screen

**Status:** Completed

**Type:** Slice

**Journey:** Connect to Tutti

**Effort:** 1

## Goal

The owner enters the address and token on screen and sees the client name.

## Links

- Parent epic [008 — Connect to Tutti](008-connect-to-tutti.md).
- Depends on [090](090-check-and-keep-the-tutti-token.md).
- Requirements: [L2](../specs/L2.md) L2-027 AC1, AC6.
- Design: [design: engine/send-jobs](../detailed-designs/engine/send-jobs/README.md), [design system: steps](../design-system/components/steps.html).
- Mocks: [setup/default](../mocks/pages/setup/default.html), [setup/connecting](../mocks/pages/setup/connecting.html), [setup/connected](../mocks/pages/setup/connected.html), [setup/token-invalid](../mocks/pages/setup/token-invalid.html), [setup/token-missing](../mocks/pages/setup/token-missing.html), [setup/certificate](../mocks/pages/setup/certificate.html), [setup/tutti-stopped](../mocks/pages/setup/tutti-stopped.html), [setup/loading](../mocks/pages/setup/loading.html), [setup/focus](../mocks/pages/setup/focus.html).

## Files likely to change

- `src/tutti-bot-web/projects/app/src/app/features/setup/setup-page/setup-page.ts`
- `src/tutti-bot-web/projects/app/src/app/features/setup/setup-page/setup-page.html`
- `src/tutti-bot-web/projects/app/src/app/features/setup/setup-page/setup-page.scss`
- `src/tutti-bot-web/projects/app/src/app/features/setup/connect-step/connect-step.ts` (new)
- `src/tutti-bot-web/projects/app/src/app/features/setup/connect-step/connect-step.html` (new)
- `src/tutti-bot-web/projects/app/src/app/features/setup/connect-step/connect-step.scss` (new)
- `src/tutti-bot-web/projects/app/src/app/features/setup/setup-api.ts` (new)
- `tests/e2e/pages/setup-page.ts` (new)
- `tests/e2e/journeys/connect.spec.ts` (new)

## Acceptance test to write first

- File: `tests/e2e/journeys/connect.spec.ts`
- Test: `connecting shows the client name at every width`
- Expected failure before the change: the screen says "Not built yet".

## Cases

- Page objects: `setup-page.ts`.
- Success: `SetupPage.connect()` shows the client name.
- Failure: A rejected token shows its reason and the field is linked to it.
- Recovery: Retry after Tutti returns succeeds without retyping the address.

## Acceptance criteria

- [x] The test above was seen to fail for that reason and now passes.
- [x] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [x] L2-027 AC1: Given setup, when the owner enters the token and Tutti address, then `GET /api/client` confirms it and the client's name is shown.
- [x] L2-027 AC6: The screens this item changes are usable at 360, 576, 768, 992 and 1200 px, with no sideways scroll or clipped control.
- [x] The screen matches the named mock states and passes the accessibility check in both themes.
- [x] `npm ci` and `npm test` pass (run where IPv6 is absent, so the two IPv6 cases of `StartFailureTests` could not run).
- [x] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
