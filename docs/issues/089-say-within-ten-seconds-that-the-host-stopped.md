# 089 Say within ten seconds that the host stopped

**Status:** Completed

**Type:** Slice

**Journey:** Sign in to Tutti Bot

**Effort:** 0.5

## Goal

The open UI notices a stopped host and recovers when it returns.

## Links

- Parent epic [007 — Sign in to Tutti Bot](007-sign-in-to-tutti-bot.md).
- Depends on [088](088-show-the-design-system-patterns-and-keep-every-screen-addressed.md).
- Requirements: [L2](../specs/L2.md) L2-041 AC4; L2-049 AC7.
- Design: [design: web/application-shell](../detailed-designs/web/application-shell/README.md), [design: security/sign-in-and-secrets](../detailed-designs/security/sign-in-and-secrets/README.md).
- Mocks: [bots/offline](../mocks/pages/bots/offline.html), [chat/offline](../mocks/pages/chat/offline.html), [sign-in/default](../mocks/pages/sign-in/default.html), [sign-in/loading](../mocks/pages/sign-in/loading.html), [sign-in/link-used](../mocks/pages/sign-in/link-used.html), [sign-in/link-expired](../mocks/pages/sign-in/link-expired.html), [sign-in/error](../mocks/pages/sign-in/error.html), [sign-in/offline](../mocks/pages/sign-in/offline.html), [sign-in/focus](../mocks/pages/sign-in/focus.html), [notice system-banner/persistent](../mocks/notifications/system-banner/persistent.html), [notice system-banner/success](../mocks/notifications/system-banner/success.html).

## Files likely to change

- `src/tutti-bot-web/projects/app/src/app/shell/shell.html`
- `src/tutti-bot-web/projects/app/src/app/shell/shell.ts`
- `src/tutti-bot-web/projects/app/src/app/core/events/event-stream.ts`
- `src/tutti-bot-web/projects/app/src/app/features/sign-in/sign-in-page/sign-in-page.ts`
- `src/tutti-bot-web/projects/app/src/app/features/sign-in/sign-in-page/sign-in-page.html`
- `src/tutti-bot-web/projects/app/src/app/features/sign-in/sign-in-page/sign-in-page.scss`
- `tests/e2e/pages/shell-page.ts`
- `tests/e2e/journeys/offline.spec.ts` (new)

## Acceptance test to write first

- File: `tests/e2e/journeys/offline.spec.ts`
- Test: `a stopped host is reported within 10 s and the screen recovers`
- Expected failure before the change: recovery does not reload the data.

## Cases

- Page objects: `shell-page.ts`.
- Success: `ShellPage.offlineBanner` appears and clears, and the sign-in states fit every width.
- Failure: Actions that change data are disabled while offline.
- Recovery: After restart the current screen reloads its data.

## Acceptance criteria

- [x] The test above was seen to fail and now passes. It failed for the missing last-read time and the sign-in screen's width, not for the named reason: recovery already reloaded the data.
- [x] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [x] L2-041 AC4: Given the host stops, when the UI notices within 10 s, then it says so and recovers when the host returns.
- [x] L2-049 AC7: The screens this item changes are usable at 360, 576, 768, 992 and 1200 px, with no sideways scroll or clipped control.
- [x] The screen matches the named mock states and passes the accessibility check in both themes.
- [x] `npm ci` and `npm test` pass (run where IPv6 is absent, so the two IPv6 cases of `StartFailureTests` could not run).
- [x] The change is UTF-8 text, tests included, with no binary file. It is 29 KiB: it was committed directly, so the 24 KiB limit for patches passed between jobs was not needed.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
