# 11 · Give a bot direction

> **Runtime:** ~2:17 · **Audience:** Tutti Bot owners · **Prerequisites:** Signed in; a bot created locally

**Video:** [11-give-a-bot-direction.mp4](11-give-a-bot-direction.mp4) · [Slides](slides.html) · **Audio:** [11-give-a-bot-direction.mp3](11-give-a-bot-direction.mp3) · **Transcript:** [script.md](script.md) · **Timed run sheet:** [run-sheet.md](run-sheet.md)

## Why this video exists
Show how an owner gives Scout durable direction through standing instructions and an exact goal, then explain what reaches the next prompt and how to recover from a refused or failed save. The UI screenshot and tests use synthetic data against Tutti Bot’s local test host and repository Tutti double.

## Learning objectives
By the end, the viewer can:
- Open **Bots → Scout → Set up → Profile** and save **Standing instructions (Markdown)**.
- Open **Goals → Add goal**, fill the exact fields and choose **Save goal**.
- Explain how owner edits reach the host, application service and SQLite.
- Recognize goal limits, approval behavior, progress notes and offline recovery.

## Key questions
| Question | What a strong answer includes |
|---|---|
| Where do standing instructions live? | In the owner-controlled agents file for that bot; maximum 8,000 characters. |
| What makes a goal different from a memory? | It is an exact bot-owned record, read directly rather than through vector search. |
| What enters a wake-up prompt? | Owner instructions and every active goal; paused and done goals are excluded. |
| What happens when a limit or save fails? | The host refuses invalid changes; text remains for retry. Pause or finish an active goal to make room. |

## Code / assets on screen
| File | What to show |
|---|---|
| `tests/e2e/journeys/goals.spec.ts` | Synthetic add, invalid title, failed POST and retained text, ten-active-goal refusal, paused retry and restart persistence. |
| `tests/e2e/journeys/goal-progress.spec.ts` | Dated progress note with unchanged goal fields. |
| `tests/e2e/journeys/goal-change.spec.ts` | Proposed title waits for approval; owner approves before it changes. |
| `src/tutti-bot-web/projects/app/src/app/features/bot-profile/bot-form/bot-form.html` | **Standing instructions (Markdown)**, owner-only help, 8,000-character limit and **Save**. |
| `src/tutti-bot-web/projects/app/src/app/features/goals/goals-page/goals-page.html` | **Add goal**, goal list, statuses and recovery states. |
| `src/tutti-bot-web/projects/app/src/app/features/goals/goal-dialog/goal-dialog.html` | **Title**, **Description**, **Status**, **Follow-up date (optional)** and **Save goal**. |
| `src/TuttiBot.Host/Features/Bots/BotEndpoints.cs` and `src/TuttiBot.Application/Bots/BotService.cs` | Owner profile PUT, validation, bot update and change notification. |
| `src/TuttiBot.Infrastructure/Data/SqliteBotStore.cs` | Per-bot profile storage. |
| `src/TuttiBot.Host/Features/Goals/GoalEndpoints.cs` | Bot-scoped GET, POST, PUT, confirm and DELETE routes. |
| `src/TuttiBot.Application/Goals/GoalService.cs` | Validate owner changes and publish bot changes. |
| `src/TuttiBot.Infrastructure/Data/SqliteGoalStore.cs` | Exact goal rows, active-count guard and dated notes. |
| `src/TuttiBot.Application/Think/ContextBuilder.cs` and `src/TuttiBot.Application/Goals/GoalsSection.cs` | Assemble owner direction and active goals for a wake-up prompt. |
| `progress.png` | 2880×1620 project-test screenshot with synthetic goal and dated progress note. |
| `docs/video/assets/port-of-spain.mp3` | Supplied original soca music bed. |

## Run sheet
See [run-sheet.md](run-sheet.md) for generated shot timings.

## Demo commands
Run the repository’s local test double and project Playwright journey:

```powershell
npx --no-install playwright test --config=tools/video/capture.config.mjs --project=journeys goals.spec.ts goal-progress.spec.ts goal-change.spec.ts goal-edit.spec.ts
```

No live Tutti service is contacted. The sample bot is Scout; the goal and note are synthetic.

## Pitfalls
Standing instructions are owner-controlled and distinct from purpose. Goals are exact records, not semantic memories. A bot can propose a goal change, but ask policy leaves the saved goal unchanged pending owner approval. Progress adds a dated note without changing goal title, description or status. The UI disables saves while the host is unreachable; a failed request leaves the dialog text available for retry. A goal that came from outside text can be marked unconfirmed and is excluded from research prompts until the owner confirms it.

## References
- `docs/journeys.md`, “Give a bot direction”.
- `docs/issues/259-verify-give-a-bot-direction.md`; `docs/specs/L2.md`, L2-002 and L2-003.
- `docs/detailed-designs/bots/manage-bots/README.md` and `tests.md`.
- `docs/architecture.md`, sections 2, 3, 5 and 6.
- `tests/e2e/journeys/goals.spec.ts`, `goal-progress.spec.ts`, `goal-change.spec.ts`, and `goal-edit.spec.ts`.
- `src/tutti-bot-web/projects/app/src/app/features/bot-profile/bot-form/bot-form.html` and `src/tutti-bot-web/projects/app/src/app/features/goals/`.
- `src/TuttiBot.Host/Features/Bots/BotEndpoints.cs`, `src/TuttiBot.Application/Bots/BotService.cs`, `src/TuttiBot.Infrastructure/Data/SqliteBotStore.cs`, `src/TuttiBot.Host/Features/Goals/GoalEndpoints.cs`, `src/TuttiBot.Application/Goals/GoalService.cs`, `src/TuttiBot.Application/Goals/GoalsSection.cs`, `src/TuttiBot.Infrastructure/Data/SqliteGoalStore.cs`, and `src/TuttiBot.Application/Think/ContextBuilder.cs`.
