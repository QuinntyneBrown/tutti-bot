# Approve an action

Audience: Tutti Bot owners who need to read a request's exact content, then approve it.

Question: Approve an action

Outcome: Follow the synthetic example through the visible UI, implementation and a check the owner can perform.

Limitations: All browser states use synthetic data and the repository Tutti double. The macOS install is explained with display-only commands; this film does not claim that macOS installation or LaunchAgent behavior was executed here. The email approval is a fake executor and is never delivered.

Objectives:

- Show the exact directed UI action and resulting state.
- Trace the behavior to the cited source lines.
- End with the directed owner check.

Source excerpt: `src/TuttiBot.Application/Actions/ApprovalService.cs:39–41` (Approve checks the current content against the saved digest before it can run the action.)

Sources:

- `docs/issues/256-verify-approve-an-action.md`
- `docs/architecture.md#7-actions-and-approvals`
- `tests/e2e/journeys/approve.spec.ts`
- `tests/TuttiBot.Host.Tests/ApprovalGateTests.cs`
- `src/TuttiBot.Application/Actions/ApprovalService.cs`

Capture assets: `renewal-review.png`, `renewal-changed.png`, `renewal-recheck.png`, `renewal-clear.png`. Captured by the project journey tests at 1920×1080 CSS pixels with device scale 1.5. All captured states contain synthetic test data.

Visual system: Existing Tutti Night, Paper and Signal tokens, Inter and JetBrains Mono from the project design system; existing film renderer and supplied Port of Spain music.

[Run sheet](run-sheet.md)
