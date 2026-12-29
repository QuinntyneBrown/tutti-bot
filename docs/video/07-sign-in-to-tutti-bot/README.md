# 07 · Sign in to Tutti Bot

## Audience and outcome

For an owner setting up Tutti Bot on Windows. The film answers how to open a single-use link and reach every screen. It follows the approved script and shows the local setup, the expected result, and a check the owner can repeat.

## Scope and limitations

The local host and test UI use TuttiBot.TestHost with the repository's loopback Tutti double and synthetic records. No live Tutti service, real credential, email, or message appears. Installation evidence is a dry run; containment evidence is an explicitly synthetic fixture. The films contain no captions or subtitle track.

## Sources

- Issue: `docs/issues/240-preserve-current-screen-on-session-recovery.md`
- Architecture: `docs/architecture.md#8-security`
- Capture test: `tests/e2e/journeys/shell.spec.ts` — a used link explains itself and a new one signs in; `tests/e2e/journeys/session-recovery.spec.ts` — recovering an expired sign-in returns the owner to the current screen
- Code excerpt: `src/TuttiBot.Host/Security/SignInLinks.cs` lines 20–22 (Redeem removes the hash before testing the deadline)
- Approved record: `direction.json`; narration: `script.md`

## Visual assets

- Test captures: `used-link.png`, `signed-in-bots.png`, `settings-open.png`, `session-ended.png`, `settings-return.png`
- Other visuals: renderer-native flow, exchange, terminal, title, and end slides from the approved `slides.json`.

## Review

The project capture test passed with synthetic data. The rendered timing sheet and frames are in [run-sheet.md](run-sheet.md) and `frames/`. The approved plan is retained unchanged in `direction.json`.
