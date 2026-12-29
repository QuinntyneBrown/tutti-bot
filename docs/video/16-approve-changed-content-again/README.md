# 16 · Approve changed content again

> **Runtime:** ~2 min · **Audience:** Tutti Bot owners reviewing proposed actions · **Prerequisites:** An approval request and familiarity with the Approvals page

**Video:** [16-approve-changed-content-again.mp4](16-approve-changed-content-again.mp4) · [Slides](slides.html) · **Audio:** [16-approve-changed-content-again.mp3](16-approve-changed-content-again.mp3) · [Transcript](script.md)

## Why this video exists
A request can change after it appears on screen. This walkthrough follows a synthetic renewal email through the digest check, stale approval response, replacement request and fresh review.

## Learning objectives
By the end, the viewer can:
- Open **Approvals**, select the renewal request and inspect its complete content.
- Click **Approve**, recognize the stale-content notice and review the replacement.
- Explain why the old digest cannot authorize changed content.
- Recover when an answer fails to save without assuming the action ran.

## Key questions
| Question | What a strong answer includes |
|---|---|
| Why does the first approval fail? | The current action content has a different digest from what the owner saw. |
| What happens to the email? | The stale request is superseded; no handler call happens for that answer. |
| What should the owner do next? | Read the full replacement request and approve that version explicitly. |
| What if the answer request fails? | The request remains waiting; reconnect, inspect, then retry. |

## Code / assets on screen
| File | What to show |
|---|---|
| `slides.json` | Animated request path, mismatch, replacement and retry states. |
| `src/tutti-bot-web/projects/app/src/app/features/approvals/approvals-page.ts` | HTTP conflict handling, replacement notice, request navigation and failed-answer message. |
| `src/tutti-bot-web/projects/app/src/app/features/approvals/approval-detail/approval-detail.html` | Full content and the **Approve** control. |
| `src/tutti-bot-web/projects/app/src/app/features/approvals/approvals-api.ts` | `POST /api/approvals/{id}/approve` with the digest. |
| `src/TuttiBot.Host/Features/Approvals/ApprovalEndpoints.cs` | The endpoint returns 409 with the current request. |
| `src/TuttiBot.Application/Actions/ApprovalService.cs` | Digest comparison, superseding and fresh draft. |
| `src/TuttiBot.Infrastructure/Data/SqliteApprovalStore.cs` | Persisted Superseded and Pending states. |
| `src/TuttiBot.Application/Actions/ActionGate.cs` | Handler is called only for approved content; changed attachments are checked again before execution. |
| `tests/TuttiBot.Host.Tests/ChangedContentTests.cs` | Changed attachment and restart recovery cases. |
| `tests/e2e/journeys/approve.spec.ts` | Changed email body, UI notice, full new body and no stale execution. |
| `tests/e2e/data/an-email.ts` | Synthetic policy HB-204-118 email and the original £412.60 body. |
| `docs/video/assets/port-of-spain.mp3` | Supplied original soca track, ducked beneath narration. |

## Run sheet
See [run-sheet.md](run-sheet.md) for generated shot timings.

## Demo commands
```powershell
npx --no-install playwright test --config=tools/video/capture.config.mjs --project=journeys approve.spec.ts
dotnet test tests/TuttiBot.Host.Tests --filter FullyQualifiedName~ChangedContentTests
```

Both suites use synthetic content, temporary local state and the repository test double. They do not send an email or contact a live service.

## Pitfalls
A stale page is not authorization for the content now stored. A 409 with a new request means review that request before another approval. A network failure is not evidence of success; the still-waiting request must be checked before retrying. An attachment can also change between approval and execution; the gate checks it again and creates a new waiting action if needed.

## References
- `docs/journeys.md`, “Approve changed content again”.
- `docs/issues/261-verify-approve-changed-content-again.md`.
- `docs/specs/L2.md`, L2-036 and L2-042.
- `docs/architecture.md`, section 7, “Actions and approvals”.
- `docs/detailed-designs/actions/gate-and-approve/README.md` and `tests.md`.
- `docs/detailed-designs/web/application-shell/README.md`.