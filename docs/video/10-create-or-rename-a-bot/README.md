# 10 · Create or rename a bot

## Audience and outcome

For an owner setting up Tutti Bot on Windows. The film answers how to name a bot, say what it is for, rename later. It follows the approved script and shows the local setup, the expected result, and a check the owner can repeat.

## Scope and limitations

The local host and test UI use TuttiBot.TestHost with the repository's loopback Tutti double and synthetic records. No live Tutti service, real credential, email, or message appears. Installation evidence is a dry run; containment evidence is an explicitly synthetic fixture. The films contain no captions or subtitle track.

## Sources

- Issue: `docs/issues/258-verify-create-or-rename-a-bot.md`
- Architecture: `docs/architecture.md#2-inside-the-host`; `docs/architecture.md#5-data`
- Capture test: `tests/e2e/journeys/bot-edit.spec.ts` — a bot is renamed and instructed, and refusals keep the text
- Code excerpt: `src/TuttiBot.Application/Bots/BotService.cs` lines 29–31 (Edit writes the existing bot then publishes its ID)
- Approved record: `direction.json`; narration: `script.md`

## Visual assets

- Test captures: `new-scout.png`, `scout-listed.png`, `scout-profile.png`, `duplicate-name.png`, `atlas-retry.png`, `atlas-saved.png`
- Other visuals: renderer-native flow, exchange, terminal, title, and end slides from the approved `slides.json`.

## Review

The project capture test passed with synthetic data. The rendered timing sheet and frames are in [run-sheet.md](run-sheet.md) and `frames/`. The approved plan is retained unchanged in `direction.json`.
