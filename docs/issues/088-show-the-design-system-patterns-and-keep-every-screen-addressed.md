# 088 Show the design system patterns and keep every screen addressed

**Status:** Completed

**Type:** Slice

**Journey:** Sign in to Tutti Bot

**Effort:** 0.5

## Goal

Every screen has its own address and uses the shared empty, loading and error patterns, checked for the whole route table.

## Links

- Parent epic [007 — Sign in to Tutti Bot](007-sign-in-to-tutti-bot.md).
- Depends on [078](078-show-the-number-of-waiting-requests-on-every-screen.md).
- Requirements: [L2](../specs/L2.md) L2-041 AC1, AC2; L2-043 AC4.
- Design: [design: web/application-shell](../detailed-designs/web/application-shell/README.md), [design system: empty state](../design-system/components/empty-state.html).
- Mocks: [not-found/default](../mocks/pages/not-found/default.html), [dialog navigation/default](../mocks/dialogs/navigation/default.html).

## Files likely to change

- `src/tutti-bot-web/projects/app/src/app/shared/load-state.ts` (new)
- `tests/e2e/journeys/screens.spec.ts` (new)
- `tests/e2e/pages/shell-page.ts`
- `tools/tests/angular-structure.test.mjs` (new)

## Acceptance test to write first

- File: `tools/tests/angular-structure.test.mjs`
- Test: `each component has its own folder and three files and no utility-class framework`
- Expected failure before the change: no check exists.

## Cases

- Page objects: `shell-page.ts`.
- Success: `ShellPage` opens each route by address and sees its heading.
- Failure: A planted component with an inline template or a utility-class dependency fails the check.
- Recovery: An unknown address shows Not found with a way back.

## Acceptance criteria

- [x] The test above was seen to fail for that reason and now passes.
- [x] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [x] L2-041 AC1: Given a signed-in owner, when using the navigation, then each screen is reachable and has its own address.
- [x] L2-041 AC2: Given a screen with no data, loading or a failed request, when shown, then it uses the design system's empty, loading or error pattern.
- [x] L2-043 AC4: Given the source, when checked, then each component has its own folder with separate `.ts`, `.html` and `.scss` files, class names follow BEM, and no utility-class framework is a dependency.
- [x] The screen matches the named mock states and passes the accessibility check in both themes.
- [x] `npm ci` and `npm test` pass (run where IPv6 is absent, so the two IPv6 cases of `StartFailureTests` could not run).
- [x] The change is UTF-8 text, tests included, with no binary file. It is 32 KiB: it was committed directly, so the 24 KiB limit for patches passed between jobs was not needed.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
