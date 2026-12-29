# 10 · Create or rename a bot

> **Runtime:** ~1:48 · **Audience:** Tutti Bot owners · **Prerequisites:** Tutti Bot signed in; no connected service needed for this local profile task

**Video:** [10-create-or-rename-a-bot.mp4](10-create-or-rename-a-bot.mp4) · [Slides](slides.html) · **Audio:** [10-create-or-rename-a-bot.mp3](10-create-or-rename-a-bot.mp3) · **Transcript:** [script.md](script.md) · **Timed run sheet:** [run-sheet.md](run-sheet.md)

## Why this video exists
Show how an owner creates a bot for a concrete purpose, renames it later, and recovers from a duplicate name or a failed save. The UI evidence comes from the repository Playwright journey and local Tutti Bot test host; names and purpose are synthetic.

## Learning objectives
By the end, the viewer can:
- Create a bot from **Bots → New bot** with a name and purpose.
- Rename it from **Set up → Name → Save**.
- Recognize case-insensitive duplicate-name validation and retry a failed save without losing text.
- Describe the UI, local host API, application validation, SQLite persistence and list refresh.

## Key questions
| Question | What a strong answer includes |
|---|---|
| What do I enter to create a bot? | A name of 1–60 characters and purpose of 1–2,000 characters; default policy and limits are applied. |
| How do I rename it? | Open **Set up**, edit **Name**, and choose **Save**. The same bot ID retains its private data. |
| What if the name is already used? | Names are unique ignoring case. The save is rejected with a field-level fix; choose another name. |
| What if saving fails? | The profile says the text remains; check fields and press **Save** again. |

## Code / assets on screen
| File | What to show |
|---|---|
| `tests/e2e/journeys/bot-edit.spec.ts` | Test-double UI journey for duplicate name, preserved input, transient HTTP 500, retry, reload, and missing-bot return. |
| `src/tutti-bot-web/projects/app/src/app/features/bots/bots-page/bots-page.html` | **New bot**, bot card, **Set up**, Active status. |
| `src/tutti-bot-web/projects/app/src/app/features/bots/bot-create-dialog/bot-create-dialog.html` | **Name**, **Purpose**, character guidance, **Create bot**, default policy and limits note. |
| `src/tutti-bot-web/projects/app/src/app/features/bot-profile/bot-form/bot-form.html` | **Name**, **Purpose**, **Standing instructions (Markdown)**, **Save**, **Discard changes**, failure message. |
| `src/TuttiBot.Host/Features/Bots/BotEndpoints.cs` | `POST /api/bots` and `PUT /api/bots/{id}`. |
| `src/TuttiBot.Application/Bots/BotService.cs` and `src/TuttiBot.Domain/Bots/Bot.cs` | Host revalidation, case-insensitive uniqueness and field limits. |
| `src/TuttiBot.Infrastructure/Data/SqliteBotStore.cs` | SQLite insert/update, unique name key and defensive duplicate refusal. |
| `tests/TuttiBot.Host.Tests/BotEditTests.cs` | Host-level duplicate-name and field-validation behavior. |
| `create-dialog.png`, `profile-duplicate.png` | 2880×1620 synthetic-data UI screenshots captured by the project Playwright test against its local test host. |
| `docs/video/assets/port-of-spain.mp3` | Supplied original soca music bed. |

## Run sheet
See [run-sheet.md](run-sheet.md) for generated shot timings.

## Demo commands
Run only the repository's local test double and project Playwright journey:

```powershell
npx --no-install playwright test --config=tools/video/capture.config.mjs --project=journeys bot-edit.spec.ts
```

The UI test covers a duplicate `finch` when `Finch` exists, preserves invalid text, simulates a PUT returning HTTP 500, retries successfully, reloads the profile and checks saved text. Its evidence is synthetic and does not contact a live Tutti service.

## Pitfalls
Names are trimmed and unique without regard to case. Creation and rename are separate actions. Purpose and standing instructions have separate limits. A network or host error keeps profile text for retry; a validation error identifies fields to fix and saves nothing. A missing bot has a separate **All bots** recovery. Bot profile changes are owner edits; a model cannot change the purpose or standing instructions.

## References
- `docs/journeys.md`, “Create or rename a bot”.
- `docs/issues/258-verify-create-or-rename-a-bot.md` and `docs/specs/L2.md`, L2-001.
- `docs/detailed-designs/bots/manage-bots/README.md` and `tests.md`.
- `docs/architecture.md`, sections 2 and 5.
- `tests/e2e/journeys/bot-edit.spec.ts` and `tests/TuttiBot.Host.Tests/BotEditTests.cs`.
- `src/TuttiBot.Host/Features/Bots/BotEndpoints.cs`, `src/TuttiBot.Application/Bots/BotService.cs`, `src/TuttiBot.Domain/Bots/Bot.cs`, `src/TuttiBot.Infrastructure/Data/SqliteBotStore.cs`.
- `src/tutti-bot-web/projects/app/src/app/features/bots/bots-page/bots-page.html`, `bot-create-dialog/bot-create-dialog.html`, and `src/tutti-bot-web/projects/app/src/app/features/bot-profile/bot-form/bot-form.html`.
