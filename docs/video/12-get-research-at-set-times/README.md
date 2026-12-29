# 12 · Get research at set times

> **Runtime:** ~1:45 · **Audience:** Tutti Bot owners · **Prerequisites:** Signed in; an active bot

**Video:** [12-get-research-at-set-times.mp4](12-get-research-at-set-times.mp4) · [Slides](slides.html) · **Audio:** [12-get-research-at-set-times.mp3](12-get-research-at-set-times.mp3) · **Transcript:** [script.md](script.md) · **Timed run sheet:** [run-sheet.md](run-sheet.md)

## Why this video exists
Show how an owner schedules daily research for Scout, how the local host turns a due time into one durable wake-up, and what happens when saving or the research safety gate fails. All names, prices and results are synthetic.

## Learning objectives
By the end, the viewer can:
- Open **Bots → Scout → Set up → Schedule and limits**.
- Add **08:00** under **New research time**, choose **Add time**, then **Save**.
- Trace the request through the bot-scoped API, SQLite, scheduler, marker and wake queue.
- Recognize the containment check and recover from a failed save.

## Key questions
| Question | What a strong answer includes |
|---|---|
| Which clock is used? | The computer’s local time zone; the scheduled row says **Every day**. |
| What makes a scheduled wake-up durable? | `CheckRunner` saves the wake-up and research marker together before enqueueing. |
| What if the host was stopped for several times? | The newest due local time covers the missed ones in one wake-up. |
| What prevents a research job from being sent? | Until the owner records the required containment check, the gate blocks the job and tells the owner why. |
| What does a save failure preserve? | Existing server settings remain in force and the local draft stays available to retry. |

## Code / assets on screen
| File | What to show |
|---|---|
| `research-times.png` | Synthetic Scout settings screen. Labels and layout follow the shipped component. |
| `src/tutti-bot-web/projects/app/src/app/features/limits/research-times/research-times.html` | **Research times**, **New research time**, **Add time**, daily row and remove control. |
| `src/tutti-bot-web/projects/app/src/app/features/limits/limits-page/limits-page.html` | **Schedule and limits**, **Discard changes**, **Save**, load and save failures. |
| `src/tutti-bot-web/projects/app/src/app/features/limits/research-times-api.ts` | Bot-scoped GET and PUT route. |
| `src/TuttiBot.Host/Features/Limits/ResearchTimeEndpoints.cs` | `PUT /api/bots/{botId}/research-times` validates and returns the saved view. |
| `src/TuttiBot.Infrastructure/Data/SqliteResearchTimeStore.cs` | Per-bot ordered times and transactional replace. |
| `src/TuttiBot.Host/Background/ResearchScheduler.cs` and `src/TuttiBot.Application/Research/ResearchTimeCheck.cs` | Fifteen-second tick and local due-time check. |
| `src/TuttiBot.Application/Changes/CheckRunner.cs` and `src/TuttiBot.Application/Research/ResearchSchedule.cs` | Wake-up plus marker save; missed-time and daylight-saving behavior. |
| `tests/e2e/journeys/research-times.spec.ts` | Synthetic persisted report and failed-save recovery against the test host and Tutti double. |
| `docs/video/assets/port-of-spain.mp3` | Supplied original soca music bed. |

## Run sheet
See [run-sheet.md](run-sheet.md) for generated shot timings.

## Demo commands
Run the project journey against the local test host and Tutti double:

```powershell
npx --no-install playwright test --config=tools/video/capture.config.mjs --project=journeys research-times.spec.ts
```

No live Tutti instance is used. Scout and the price report in the test are synthetic.

## Pitfalls
Adding a time edits the page draft; **Save** persists it. A local clock time can be skipped or repeated by daylight-saving changes; the scheduler resolves a skipped time at the next valid minute and runs a repeated time once. Missed times while stopped coalesce. Scheduling alone does not bypass the required owner-recorded containment check. Restricted profile configuration still depends on the owner’s Tutti environment.

## References
- `docs/journeys.md`, “Get research at set times”.
- `docs/issues/193-platform-fixtures.md` and `docs/specs/L2.md`, L2-008 and L2-051.
- `docs/architecture.md`, sections 2, 3, 8 and 10.
- `docs/detailed-designs/wake-cycle/detect-changes/README.md` and `tests.md`.
- `docs/detailed-designs/actions/contain-untrusted-content/README.md`.
- `src/tutti-bot-web/projects/app/src/app/features/limits/research-times/` and `limits-page/`.
- `src/TuttiBot.Host/Features/Limits/ResearchTimeEndpoints.cs`, `src/TuttiBot.Infrastructure/Data/SqliteResearchTimeStore.cs`, `src/TuttiBot.Host/Background/ResearchScheduler.cs`, `src/TuttiBot.Application/Research/ResearchTimeCheck.cs`, and `src/TuttiBot.Application/Changes/CheckRunner.cs`.
- `tests/e2e/journeys/research-times.spec.ts`.
