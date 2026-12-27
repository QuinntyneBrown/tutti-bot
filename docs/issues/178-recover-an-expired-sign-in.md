# 178 Recover an expired sign-in

**Status:** Open

**Type:** Slice

**Journey:** Recover an expired sign-in

**Effort:** 0.5

## Goal

A 12-hour-old session leads to the sign-in screen with instructions, and a new link returns to the same screen.

## Links

- Parent epic [049 — Recover an expired sign-in](049-recover-an-expired-sign-in.md).
- Depends on [089](089-say-within-ten-seconds-that-the-host-stopped.md).
- Requirements: [L2](../specs/L2.md) L2-041 AC1.
- Design: [design: security/sign-in-and-secrets](../detailed-designs/security/sign-in-and-secrets/README.md), [design: web/application-shell](../detailed-designs/web/application-shell/README.md).
- Mocks: [sign-in/session-expired](../mocks/pages/sign-in/session-expired.html).

## Files likely to change

- `src/tutti-bot-web/projects/app/src/app/core/session/session-interceptor.ts`
- `src/tutti-bot-web/projects/app/src/app/features/sign-in/sign-in-page/sign-in-page.ts`
- `src/tutti-bot-web/projects/app/src/app/features/sign-in/sign-in-page/sign-in-page.html`
- `src/tutti-bot-web/projects/app/src/app/features/sign-in/sign-in-page/sign-in-page.scss`
- `tests/e2e/journeys/expired-session.spec.ts` (new)
- `tests/e2e/pages/sign-in-page.ts`

## Acceptance test to write first

- File: `tests/e2e/journeys/expired-session.spec.ts`
- Test: `an expired session shows how to sign in again`
- Expected failure before the change: a 401 leaves a broken screen.

## Cases

- Page objects: `sign-in-page.ts`.
- Success: `SignInPage` shows the expired state; a new link returns to the asked address.
- Failure: A changing request with an expired session changes nothing.
- Recovery: After sign-in the screen loads normally.

## Acceptance criteria

- [ ] The test above was seen to fail for that reason and now passes.
- [ ] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [ ] L2-041 AC1 (return address): Given a signed-in owner, when using the navigation, then each screen is reachable and has its own address.
- [ ] The screen matches the named mock states and passes the accessibility check in both themes.
- [ ] `npm ci` and `npm test` pass.
- [ ] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
