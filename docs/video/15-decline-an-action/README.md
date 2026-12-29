# Decline a request and keep it from running

A short owner walkthrough of the real Approvals page and decline path, using the repository's synthetic Playwright journey. The request is an invented email renewal used by the test double.

## Audience and outcome
For Tutti Bot owners deciding whether a proposed outside action should proceed. Viewers learn where to review the complete request, how to decline, what the app shows, and how a stale tab or failed save behaves.

## Limitations
This episode demonstrates the shipped web approval flow. It does not show WhatsApp. Decline records the owner's decision and prevents execution; it cannot recall work already completed by a different prior approval. A failed answer stays pending for retry. The stale-tab conflict is an explicit host response, not a second send attempt.

## Learning objectives
By the end, the viewer can:
- Open **Approvals**, select a request, and review its full content.
- Click **Decline** and recognize the **Declined** and **Nothing was done.** result.
- Explain the Waiting → Declined transition, SQLite update and refresh event.
- Recover from a failed save and recognize a stale-tab conflict.

## Key questions
| Question | What a strong answer includes |
|---|---|
| What does Decline do? | Closes the pending approval and its waiting action as Declined; it does not call an action handler. |
| What should the owner check first? | The complete recipient, subject and body, the reason and expiry in the chosen request. |
| What if a stale tab approves? | The host returns a conflict because the request is closed; nothing runs. |
| What if saving fails? | The request stays pending and the page offers a retry. |

## Code / assets on screen
| File | What to show |
|---|---|
| `declined-state.png` | Real test-captured Approvals empty state and Declined toast. |
| `src/tutti-bot-web/projects/app/src/app/features/approvals/approvals-page/approvals-page.html` | **Approvals**, Requests, Chosen request, and empty state. |
| `src/tutti-bot-web/projects/app/src/app/features/approvals/approval-detail/approval-detail.html` | Full request facts and **Decline** action. |
| `src/tutti-bot-web/projects/app/src/app/features/approvals/approvals-api.ts` | `POST /api/approvals/{id}/decline`. |
| `src/TuttiBot.Host/Features/Approvals/ApprovalEndpoints.cs` | Route delegates to `ApprovalService.Decline`. |
| `src/TuttiBot.Application/Actions/ApprovalService.cs` | Closes request and action; publishes `approvals`. |
| `src/TuttiBot.Infrastructure/Data/SqliteApprovalStore.cs` | Compare-and-set close while both rows are Pending/Waiting. |
| `tests/TuttiBot.Host.Tests/DeclineTests.cs` | Persistent Declined state, repeated decline, stale approval and zero executions. |
| `tests/e2e/journeys/decline.spec.ts` | UI toast, empty state and stale-tab demonstration. |
| `docs/video/assets/port-of-spain.mp3` | Supplied original soca bed, ducked beneath narration. |

## Run sheet
See [run-sheet.md](run-sheet.md) for generated shot timings.

## Demo commands
```powershell
npx --no-install playwright test --config=tools/video/capture.config.mjs --project=journeys decline.spec.ts
dotnet test tests/TuttiBot.Host.Tests --filter FullyQualifiedName~DeclineTests
```

Both tests use synthetic data, a temporary host and the repository's Tutti test double. They do not send email or contact a live service.

## Pitfalls
A stale view is not permission to run: the host decides against the persisted state. If the answer request fails, do not assume the decision was saved; the request remains open. Decline cannot reverse an action that already reached its handler.

## References
- `docs/journeys.md`, “Decline an action”.
- `docs/issues/260-verify-decline-an-action.md`.
- `docs/architecture.md`, section 7, “Actions and approvals”.
- `docs/detailed-designs/actions/gate-and-approve/README.md` and `tests.md`.
- `src/tutti-bot-web/projects/app/src/app/features/approvals/`.
- `tests/TuttiBot.Host.Tests/DeclineTests.cs` and `tests/e2e/journeys/decline.spec.ts`.
