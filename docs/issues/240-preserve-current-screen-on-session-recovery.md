# 240 Preserve current screen across expired sign-in recovery

**Status:** Completed

**Type:** Slice

**Journey:** Sign in to Tutti Bot

**Effort:** 0.25

## Goal

When the owner's session expires or they open a protected URL while signed out, redeem the fresh sign-in link and return them to the exact screen they were on (validating the return URL stays local).

## Links

- [L2-049](../specs/L2.md#l2-049-loopback-only-with-session-and-csrf-protection)
- [sign-in-and-secrets design](../detailed-designs/security/sign-in-and-secrets/README.md)

## Acceptance criteria

- [x] Given an unauthenticated visit to a protected route such as `/settings`, when redirected to `/sign-in`, then redeeming a fresh single-use sign-in link navigates back to `/settings`.
- [x] Given a 401 session expiry while on a route such as `/policy`, when redirected to `/sign-in#expired`, then redeeming a fresh link navigates back to `/policy`.
- [x] Given a `returnUrl` that does not start with `/` or starts with `//`, when redeeming a link, then it is ignored and falls back to `/bots` (or `/setup` when `next=setup`).

## Definition of done

- [x] Check requirements and trace coverage.
- [x] Verify journey mapping.
- [ ] Check affected Magic Patterns states — N/A: navigation behaviour only.
- [ ] Check HTML mocks in both themes — N/A: no visual change.
- [ ] Verify component and token reuse — N/A: no visual change.
- [x] Review detailed design.
- [x] Demonstrate a failing acceptance test, implement and run npm test.
- [x] Update requirements, issue and epic.

## Notes

`returnUrl` is stored in `sessionStorage` (`tutti-bot.return-url`) when landing on `/sign-in?returnUrl=...` so opening a fresh `#token=...` link in the same tab preserves it across query replacement.

Verified: `session-interceptor.spec.ts` (4/4), `sign-in-page.spec.ts` (10/10), Angular production build, and Playwright E2E `session-recovery.spec.ts` & `shell.spec.ts` (5/5).
