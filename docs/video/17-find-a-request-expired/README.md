# 17 · Find a request expired

> **Runtime:** ~2 min · **Audience:** Tutti Bot owners reviewing requests · **Prerequisites:** An approval request and access to the Approvals page

**Video:** [17-find-a-request-expired.mp4](17-find-a-request-expired.mp4) · [Slides](slides.html) · **Audio:** [17-find-a-request-expired.mp3](17-find-a-request-expired.mp3) · **Transcript:** [script.md](script.md)

## Why this video exists
An unanswered request must never remain an available authorization. This walkthrough follows a synthetic email request past its deadline, finds the expired record, and handles a stale tab that still offers Approve.

## Learning objectives
By the end, the viewer can:
- Open **Approvals**, select the email request, and inspect its expiry and exact content.
- Recognize **Expired** and the message that nothing ran and it cannot be approved.
- Explain the host's periodic, startup, and answer-time expiry checks.
- Recover from a stale tab without treating a late click as a successful send.

## Key questions
| Question | What a strong answer includes |
|---|---|
| What happens at expiry? | The approval and action become Expired; the email handler is not called. |
| Where can I find the request? | **Approvals**, then select the row marked **Expired**. The UI retains recent expired requests. |
| What if another tab still shows **Approve**? | The host checks the deadline, returns a conflict with the expired request, and runs nothing. |
| How do I continue? | Ask the bot to propose a new request if the task is still needed, then review that request from the beginning. |

## Code / assets on screen
| File | What to show |
|---|---|
| `expired-state.png` | Actual Playwright test-double capture of an expired request and stale-tab toast. |
| `slides.json` | Animated approval path, deadline, durable state and stale-answer recovery. |
| `src/tutti-bot-web/projects/app/src/app/features/approvals/approvals-page.html` | **Approvals**, request list and chosen-request region. |
| `src/tutti-bot-web/projects/app/src/app/features/approvals/approval-list/approval-list.html` | **Expired** badge on the row. |
| `src/tutti-bot-web/projects/app/src/app/features/approvals/approval-detail/approval-detail.html` | Expired explanation, **Expires** fact and absent answer controls. |
| `src/tutti-bot-web/projects/app/src/app/features/approvals/approvals-api.ts` | `POST /api/approvals/{id}/approve` and decline calls. |
| `src/tutti-bot-web/projects/app/src/app/features/approvals/approvals-page/approvals-page.ts` | A stale answer's 409 response, **Nothing was done** toast and refreshed request. |
| `src/TuttiBot.Application/Actions/ApprovalExpiry.cs` | Pending requests at or before the current time close as Expired. |
| `src/TuttiBot.Application/Actions/ApprovalService.cs` | Answer-time deadline check before an approval can run. |
| `src/TuttiBot.Host/Background/ApprovalExpiryService.cs` | Expiry pass at startup and once per minute. |
| `src/TuttiBot.Host/Features/Approvals/ApprovalEndpoints.cs` | 409 response detail for an expired answer. |
| `src/TuttiBot.Infrastructure/Data/SqliteApprovalStore.cs` | Compare-and-set close of the approval and action state. |
| `tests/e2e/journeys/expired.spec.ts` | UI expiry, stale second tab, no buttons, no execution and reload persistence. |
| `tests/TuttiBot.Host.Tests/ExpiryTests.cs` | 24-hour boundary and expiry while stopped. |
| `docs/detailed-designs/actions/gate-and-approve/README.md` | Lifetime, state and approval behavior. |
| `docs/architecture.md` | Sections 5, 7 and 10: local data, action states and failure behavior. |
| `docs/video/assets/port-of-spain.mp3` | Supplied original soca, mixed under narration. |

## Run sheet
See [run-sheet.md](run-sheet.md) for generated shot timings.

## Demo commands
```powershell
npx --no-install playwright test --config=tools/video/capture.config.mjs --project=journeys expired.spec.ts
dotnet test tests/TuttiBot.Host.Tests --filter FullyQualifiedName~ExpiryTests
```

Both suites use synthetic requests and the repository Tutti double. The Playwright case uses two tabs and deliberately makes one stop receiving events. It confirms the late click runs no handler. No email is sent.

## Pitfalls
An **Expired** request is retained in the list but is not waiting. A stale tab may show **Approve** until it receives a refresh; the host's deadline check is authoritative. A failed or late answer is not evidence that an email was sent. A replacement request is a new decision and must be read in full.

## References
- `docs/journeys.md`, “Find a request expired”.
- `docs/issues/262-verify-find-a-request-expired.md`.
- `docs/specs/L2.md`, L2-037.
- `docs/architecture.md`, sections 5, 7 and 10.
- `docs/adr/0010-actions-policy-and-approvals.md`.
- `docs/detailed-designs/actions/gate-and-approve/README.md` and `tests.md`.
- `docs/detailed-designs/web/application-shell/README.md`.
