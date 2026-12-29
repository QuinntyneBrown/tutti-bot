# 04 · Get a job's result

> **Runtime:** about 2½ minutes (2:36) · **Audience:** Tutti Bot owners · **Prerequisites:** the local app

**Video:** [04-get-a-jobs-result.mp4](04-get-a-jobs-result.mp4) · **Slides:** [slides.html](slides.html) · **Audio:** [04-get-a-jobs-result.mp3](04-get-a-jobs-result.mp3) · **Transcript:** [script.md](script.md) · [Timed run sheet](run-sheet.md)

## Why this video exists
A finished research job is useful only when its handled answer reaches you. This episode traces the result through the host, shows where to find the ended job and the reply, and covers restart and failed-read recovery.

## Learning objectives
By the end, the viewer can:
- Open **Jobs**, choose **Done**, and inspect the ended research job.
- Use **Job succeeded** → **Open chat** to find the handled answer.
- Explain how the host saves, handles and wakes the bot for an ended job.
- Recover after a host restart or failed job detail request.

## Key questions
| Question | What a strong answer includes |
|---|---|
| Where does the answer appear? | In the chat that started the action; the completion notice can open that chat. |
| What saves the ending? | JobUpdates saves state and result; JobResultDispatcher invokes the purpose handler and marks it handled. |
| What happens across a host stop? | On start, EngineFollower reads unfinished jobs; saved handling and wake-up state continue once. |
| What if the job fails? | The bot reports Tutti's reason. A schema-invalid answer gets one retry; then no action runs. |
| Does the Jobs drawer always keep the raw answer? | No. The host can consume and erase it; use the chat reply for the handled result. |

## Code / assets on screen
| File | What to show |
|---|---|
| `tests/e2e/journeys/job-result.spec.ts` | Synthetic result, **Job succeeded** notice, **Open chat**, reply in the originating chat. |
| `tests/e2e/journeys/job-detail.spec.ts` | Jobs row and drawer, failure notice and **Try again** recovery. |
| `tests/TuttiBot.Host.Tests/JobEndedTests.cs` | Ended result wakes the bot and lands in its chat; failed/cancelled reason. |
| `tests/TuttiBot.Host.Tests/JobResultTests.cs` | Result handling after restart, once; invalid schema retry behavior. |
| `src/TuttiBot.Application/Engine/JobUpdates.cs` | Monotonic terminal state and result saved on the request. |
| `src/TuttiBot.Application/Engine/JobResultDispatcher.cs` | Purpose handler, handled marker, job-ended signal. |
| `src/TuttiBot.Application/Changes/JobEndedCheck.cs` | Result or Tutti failure reason becomes a bot change. |
| `src/TuttiBot.Application/Engine/EngineFollower.cs` | Re-read unfinished jobs, then dispatch ended requests. |
| `src/TuttiBot.Host/Features/Jobs/JobEndpoints.cs` and `JobViews.cs` | Jobs list and detail routes and views. |
| `src/tutti-bot-web/projects/app/src/app/features/jobs/jobs-page/jobs-page.html` | **Jobs**, status tabs including **Done**. |
| `src/tutti-bot-web/projects/app/src/app/features/jobs/job-drawer/job-drawer.html` | **Result**, consumed-answer note, failed-load message and **Try again**. |
| `docs/detailed-designs/engine/follow-jobs/README.md` | Stream, callback, saved result and purpose handling. |
| `docs/detailed-designs/platform/recovery/README.md` | Startup reconciliation of accepted jobs and wake-ups. |
| `docs/issues/232-stop-before-result.md` | Result finishing while the host is stopped. |

## Run sheet
See [run-sheet.md](run-sheet.md) for the generated timed shots.

## Demo commands
Run the isolated result journey against the test double:

```powershell
npx --no-install playwright test --config=tools/video/capture.config.mjs --project=journeys tests/e2e/journeys/job-result.spec.ts
```

Run the Host result and restart coverage:

```powershell
dotnet test tests/TuttiBot.Host.Tests --filter FullyQualifiedName~JobEndedTests
dotnet test tests/TuttiBot.Host.Tests --filter FullyQualifiedName~JobResultTests
```

In the app, open **Jobs**, choose **Done**, then open **Research: What does it cost?**. When **Job succeeded** appears, choose **Open chat**. The synthetic example returns “It costs 99 EUR today.”

## Pitfalls
The Jobs page is an audit view, not the only delivery channel. The result handler can consume and erase the raw answer from the job detail, while the bot's handled reply remains in chat. A failed result is reported as a reason, not as a success. A schema-invalid successful output is retried once. If the local host is stopped, delivery waits for it to start and reconcile the job. These behaviors are covered with synthetic data and the Tutti test double; they do not demonstrate live service availability.

## References
- `docs/architecture.md`, sections 2, 4 and 10.
- `docs/specs/L2.md`, L2-005, L2-030, L2-061 and L2-062.
- `docs/detailed-designs/engine/follow-jobs/README.md` and `tests.md`.
- `docs/detailed-designs/wake-cycle/detect-changes/README.md`.
- `docs/detailed-designs/platform/recovery/README.md`.
- `docs/issues/232-stop-before-result.md` and `264-verify-resume-after-a-restart.md`.
