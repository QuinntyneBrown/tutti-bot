# Withstand hostile content

[Generated run sheet](run-sheet.md) · Approved direction and assets for episode 14.

## Audience and question

For Tutti Bot owners who need to understand withstand hostile content. The question is: how does the owner complete this journey and verify the result?

## Outcome and limits

The film follows the approved path through the local test host and synthetic data. It shows the concrete control, the visible outcome, and a source excerpt. It does not claim live external activity.

## Objectives

- Show the approved user action and its result.
- Trace the relevant host and storage behavior.
- End with the owner check named in the approved script.

## Implementation and sources

The test records synthetic containment and scripts a hostile summary. ResearchPrompt limits inputs. ActionGate.Decide calls TaintRule.Asks, stores a pending request and publishes approvals. POST /api/approvals/{id}/approve verifies the content before dispatch. HostileContentTests covers restart and blocked external effects.

- `docs/issues/239-verify-research-time-containment-gate-and-minimal-prompt.md`
- `docs/architecture.md#8-security`
- `docs/architecture.md#11-tests-that-matter-most`
- `tests/e2e/journeys/tainted-research.spec.ts`
- `tests/TuttiBot.Host.Tests/HostileContentTests.cs`
- `src/tutti-bot-web/projects/app/src/app/features/approvals/approval-detail/approval-detail.html`
- `src/TuttiBot.Application/Research/ResearchPrompt.cs`

Code excerpt context:

- `src/TuttiBot.Application/Actions/ActionGate.cs` L42–43: Decide forces Ask for outside-influenced research before policy lookup.

## Visual assets

The screen captures come from the repository's Playwright journey tests and TuttiBot.TestHost. They use synthetic fixtures and no live product services.

- `outside-warning.png` — shot 3, captured via `outside` with synthetic test state: Use the test containment fixture and three scripted outputs. Send Find a price. Open Approvals and choose Who else sells. Assert the notice before the width sweep..
- `camera-question.png` — shot 4, captured via `outside` with synthetic test state: Assert the entire repeated question with approvals.fact and the restricted Sent to value. Frame the start of Question and destination, keeping all text intact..
- `camera-consent.png` — shot 7, captured via `outside` with synthetic test state: After checking full Question and Sent to, restore desktop size and scroll the enabled footer into view. Only the synthetic shop question is pending..
- `research-cleared.png` — shot 8, captured via `outside` with synthetic test state: After the click wait for zero rows and Nothing needs you. Verify separately that the double received exactly two research jobs in total..

The opening, transitions, flow, exchange, terminal, and closing visuals use the checked-in renderer and Tutti design tokens. Narration, pacing, emphasis, pauses, visual cues, and transitions follow `direction.json` verbatim.
