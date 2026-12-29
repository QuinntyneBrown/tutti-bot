# 08 · Connect to Tutti

## Audience and outcome

For an owner setting up Tutti Bot on Windows. The film answers how to enter tutti's token and accept where your data goes. It follows the approved script and shows the local setup, the expected result, and a check the owner can repeat.

## Scope and limitations

The local host and test UI use TuttiBot.TestHost with the repository's loopback Tutti double and synthetic records. No live Tutti service, real credential, email, or message appears. Installation evidence is a dry run; containment evidence is an explicitly synthetic fixture. The films contain no captions or subtitle track.

## Sources

- Issue: `docs/issues/241-add-settings-replace-token-dialog.md`
- Architecture: `docs/architecture.md#4-working-with-the-engine`; `docs/architecture.md#8-security`
- Capture test: `tests/e2e/journeys/connect.spec.ts` — connecting shows the client name at every width; `tests/e2e/journeys/connect.spec.ts` — a refused connection says why, and a retry needs no address again; `tests/e2e/journeys/setup-model.spec.ts` — setup states what leaves the computer, then the first bot answers
- Code excerpt: `src/TuttiBot.Application/Engine/EngineConnection.cs` lines 55–57 (ConnectAsync after client verification)
- Approved record: `direction.json`; narration: `script.md`

## Visual assets

- Test captures: `connect-ready.png`, `client-found.png`, `token-refused.png`, `consent-empty.png`, `consent-ready.png`, `first-bot.png`
- Other visuals: renderer-native flow, exchange, terminal, title, and end slides from the approved `slides.json`.

## Review

The project capture test passed with synthetic data. The rendered timing sheet and frames are in [run-sheet.md](run-sheet.md) and `frames/`. The approved plan is retained unchanged in `direction.json`.
