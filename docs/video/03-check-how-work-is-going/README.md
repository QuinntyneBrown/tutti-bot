# 03 · Check how work is going

> **Runtime:** about 2¼ minutes · **Audience:** Tutti Bot owners · **Prerequisites:** the local app

**Video:** [03-check-how-work-is-going.mp4](03-check-how-work-is-going.mp4) · **Slides:** [slides.html](slides.html) · **Audio:** [03-check-how-work-is-going.mp3](03-check-how-work-is-going.mp3) · **Transcript:** [script.md](script.md) · [Timed run sheet](run-sheet.md)

## Why this video exists
When a job is waiting, you need a quick answer without asking a model to guess. This episode shows the chat progress control, the saved states it reports, and how to recover when the progress request itself fails.

## Learning objectives
By the end, the viewer can:
- Ask for progress with **How’s it going?** or the matching chat phrase.
- Read queued, running, approval, completed and failed work with its detail.
- Explain why progress works while Tutti is stopped and how to retry a failed read.

## Key questions
| Question | What a strong answer includes |
|---|---|
| Does this ask the model? | No. A matching phrase bypasses the wake queue; the progress button posts directly to the host. |
| What does the answer cover? | Up to 20 unfinished items plus items that ended in the last 24 hours, with available waiting details. |
| What if Tutti is stopped? | The host returns saved states and the last-read time; the app can still ask the local host. |
| What if the request fails? | The inline notice says “The progress wasn’t read. Try again.” Use the progress button again. |

## Code / assets on screen
| File | What to show |
|---|---|
| `tests/e2e/journeys/progress.spec.ts` | Button, no-model-call source label, saved list, stopped Tutti, retry and accessibility checks. |
| `tests/TuttiBot.Host.Tests/ProgressTests.cs` | Exact states, reasons, unchanged engine job count and last-read behaviour. |
| `src/tutti-bot-web/projects/app/src/app/features/chat/chat-page/chat-page.html` | **How’s it going?** control and the failed-read retry message. |
| `src/tutti-bot-web/projects/app/src/app/features/chat/chat-api.ts` | `POST /api/bots/{id}/progress`. |
| `src/TuttiBot.Host/Features/Chat/ProgressEndpoints.cs` | Host route and bot lookup. |
| `src/TuttiBot.Application/Chat/ProgressReport.cs` | Reads saved actions and jobs; formats state, detail and last read. |
| `src/TuttiBot.Infrastructure/Data/SqliteProgressStore.cs` | Saved action/job queries and the 24-hour window. |
| `docs/detailed-designs/chat/chat-with-a-bot/diagrams/sequence-progress.png` | Owner-to-chat-to-host progress sequence. |

## Run sheet
See [run-sheet.md](run-sheet.md) for the generated timed shots.

## Demo commands
Run the synthetic journey against the repository test double:

```powershell
npx --no-install playwright test --config=tools/video/capture.config.mjs --project=journeys tests/e2e/journeys/progress.spec.ts
```

In the local app, open **Bots**, choose the synthetic bot **Mira**, then open its chat. Click **How’s it going?**. Read each title, detail and status in the answer. To use the text shortcut, type `How's it going?` and click **Send**. In the test journey, seed a queued job with “Waiting for a free slot on this computer,” a running research request, an action waiting for approval, and recent completed and failed actions. Stop the Tutti double and ask again; compare the states and read time. To demonstrate recovery, abort one `POST /api/bots/{id}/progress` request, then click **How’s it going?** again.

## Pitfalls
The report is a snapshot, not a live stream. It covers at most 20 unfinished items plus items that ended in the last 24 hours; owner replies are not progress items. A stopped Tutti means the report uses locally saved states and says when Tutti was last read. “Tutti stopped” and “the local host is unreachable” are different failures: the progress control is disabled when the browser cannot reach the host. E2E and host tests use the Tutti double and synthetic data; they do not establish live Tutti availability.

## References
- `docs/architecture.md`, sections 2, 4 and 10.
- `docs/specs/L2.md`, L2-014.
- `docs/detailed-designs/chat/chat-with-a-bot/README.md` and `tests.md`.
- `docs/issues/257-verify-check-how-work-is-going.md`.
- `tests/TuttiBot.Host.Tests/ProgressTests.cs` and `tests/e2e/journeys/progress.spec.ts`.
