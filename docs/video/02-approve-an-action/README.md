# 02 · Approve an action

> **Runtime:** about 2¼ minutes · **Audience:** Tutti Bot owners · **Prerequisites:** the local app

**Video:** [02-approve-an-action.mp4](02-approve-an-action.mp4) · **Slides:** [slides.html](slides.html) · **Audio:** [02-approve-an-action.mp3](02-approve-an-action.mp3) · **Transcript:** [script.md](script.md) · [Timed run sheet](run-sheet.md)

## Why this video exists
Approval is a content check with a state transition behind it. This film follows a synthetic email request from the Approvals screen through the host and SQLite, then shows what happens if the content changes or the answer request fails.

## Learning objectives
By the end, the viewer can:
- Open a waiting request and inspect its full recipient, subject, body, reason and expiry.
- Approve or decline using the exact controls shown in the UI.
- Explain how a digest prevents changed content from running under an old approval.
- Recover from changed content or a failed answer request.

## Key questions
| Question | What a strong answer includes |
|---|---|
| What does approval cover? | The exact saved action content shown in the request. |
| What happens after a change? | The old request is superseded; the screen shows a fresh request and nothing runs. |
| What if the answer request fails? | The request remains waiting and can be answered again. |

## Code / assets on screen
| File | What to show |
|---|---|
| `tests/e2e/journeys/approvals-read.spec.ts` | Full recipient, subject and body; exact wording and viewport checks. |
| `tests/e2e/journeys/approve.spec.ts` | Double approve, changed content, and a failed answer followed by retry. |
| `tests/e2e/data/an-email.ts` | The synthetic long subject, body and changed amount. |
| `src/tutti-bot-web/projects/app/src/app/features/approvals/approvals-page/approvals-page.html` | Requests list, selected detail and answer actions. |
| `src/tutti-bot-web/projects/app/src/app/features/approvals/approvals-api.ts` | List and approve API requests; approval sends ID and digest. |
| `src/TuttiBot.Host/Features/Approvals/ApprovalEndpoints.cs` | GET and answer routes; 409 includes the current request. |
| `src/TuttiBot.Application/Actions/ApprovalService.cs` | Expiry and digest checks, one state transition, then gate execution. |
| `src/TuttiBot.Application/Actions/ActionGate.cs` | Only gate calls the handler, using approved snapshot values. |
| `src/TuttiBot.Infrastructure/Data/SqliteApprovalStore.cs` | Durable approval content and Waiting to Running transition. |
| `src/TuttiBot.Host/Features/Events/EventEndpoints.cs` | Server-sent change events that let the UI refresh. |
| `docs/detailed-designs/actions/gate-and-approve/diagrams/sequence-approve.png` | Exact-content approval sequence. |

## Run sheet
See [run-sheet.md](run-sheet.md) for the generated timed shots.

## Demo commands
Using the local test journey, propose an `email.send` action with `tests/e2e/data/an-email.ts`. Open **Approvals**, choose the renewal request, and inspect **Bot**, **Why**, **Expires**, **To**, **Subject** and **Body**. Choose **Approve and send**. In the changed-content case, change the stored body as `approve.spec.ts` does, then choose **Approve and send** again. Confirm the changed-content notice and new amount; inspect and answer the fresh request. The journey runs against Tutti Bot's test double and synthetic data.

## Pitfalls
Do not approve from a subject line alone: the detail view is designed to show the entire content. The approval digest is checked against the current action at answer time. A content mismatch refuses the old answer and returns the new request. A failed answer request leaves the request waiting. The synthetic e2e example verifies the host and UI against the test double; it does not verify delivery through a live mail service.

## References
- `docs/architecture.md`, section 7, Actions and approvals.
- `docs/detailed-designs/actions/gate-and-approve/README.md` and `tests.md`.
- `docs/issues/256-verify-approve-an-action.md`.
- `tests/e2e/journeys/approve.spec.ts` and `approvals-read.spec.ts`.
