# Decline an action

[Generated run sheet](run-sheet.md) · Approved direction and assets for episode 15.

## Audience and question

For Tutti Bot owners who need to understand decline an action. The question is: how does the owner complete this journey and verify the result?

## Outcome and limits

The film follows the approved path through the local test host and synthetic data. It shows the concrete control, the visible outcome, and a source excerpt. It does not claim live external activity.

## Objectives

- Show the approved user action and its result.
- Trace the relevant host and storage behavior.
- End with the owner check named in the approved script.

## Implementation and sources

POST /api/approvals/{id}/decline invokes ApprovalService.Decline and SqliteApprovalStore.Close in a transaction. The approvals change refreshes connected views. A stale POST /api/approvals/{id}/approve receives 409 for this closed request. DeclineTests also covers already approved requests.

- `docs/issues/260-verify-decline-an-action.md`
- `docs/architecture.md#7-actions-and-approvals`
- `tests/e2e/journeys/decline.spec.ts`
- `tests/TuttiBot.Host.Tests/DeclineTests.cs`
- `src/tutti-bot-web/projects/app/src/app/features/approvals/approval-detail/approval-detail.html`
- `src/TuttiBot.Application/Actions/ApprovalService.cs`

Code excerpt context:

- `src/TuttiBot.Application/Actions/ApprovalService.cs` L28–28: Approve checks for a closed request before the action can run.

## Visual assets

The screen captures come from the repository's Playwright journey tests and TuttiBot.TestHost. They use synthetic fixtures and no live product services.

- `renewal-mail.png` — shot 2, captured via `refuse` with synthetic test state: Use propose with anEmail, open Approvals. Wait for enabled approval and frame the synthetic renewal subject and £412.60 body..
- `decline-mail.png` — shot 3, captured via `refuse` with synthetic test state: Create the stale tab with events aborted and wait for stale.approve enabled. On the original page holdAnswers and frame the enabled Decline before clicking..
- `decline-pending.png` — shot 4, captured via `refuse` with synthetic test state: While holdAnswers is active, assert approvals.declining disabled before release..
- `decline-confirmed.png` — shot 5, captured via `refuse` with synthetic test state: Call release and capture immediately with Declined toast and Nothing needs you visible together..
- `old-tab.png` — shot 8, captured via `refuse` with synthetic test state: Use only the second tab from decline.spec.ts with events aborted. Verify stale.approve still enabled for the same request after the first tab confirmed decline..
- `already-closed.png` — shot 9, captured via `refuse` with synthetic test state: Wait for stale.toast Nothing was done and This request was already closed. Capture before dismissal. Assert tuttiBot.executed() equals an empty array..

The opening, transitions, flow, exchange, terminal, and closing visuals use the checked-in renderer and Tutti design tokens. Narration, pacing, emphasis, pauses, visual cues, and transitions follow `direction.json` verbatim.
