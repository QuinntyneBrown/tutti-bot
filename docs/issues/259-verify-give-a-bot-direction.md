# 259 Verify give a bot direction journey end to end

**Status:** Completed

**Type:** Slice

**Journey:** Give a bot direction

**Effort:** 0.25

## Goal

Audit and verify the `Give a bot direction` journey against its linked L2 acceptance criteria and automated Host and Playwright E2E test suites.

## Links

- [L2-002](../specs/L2.md#l2-002-agents-file-and-purpose)
- [L2-003](../specs/L2.md#l2-003-goals)

## Acceptance criteria

- [x] L2-002 — Agents file and purpose remain owner-controlled, isolated per bot, and reflected in prompts (`BotEditTests`, `bot-edit.spec.ts`).
- [x] L2-003 — Goals persist exactly, enforce limits, require approval on bot-proposed changes, record progress notes, and handle offline/retry states (`GoalTests`, `GoalEditTests`, `GoalChangeTests`, `GoalProgressTests`, `goals.spec.ts`, `goal-edit.spec.ts`, `goal-change.spec.ts`, `goal-progress.spec.ts`).

## Definition of done

- [x] Check requirements and trace coverage.
- [x] Verify journey mapping.
- [x] Check affected Magic Patterns states — N/A: verification slice.
- [x] Check HTML mocks in both themes — N/A: verification slice.
- [x] Verify component and token reuse — N/A: verification slice.
- [x] Review detailed design.
- [x] Run targeted Host and Playwright E2E tests.
- [x] Update requirements, issue and epic.

## Notes

- Verified `GoalTests`, `GoalEditTests`, `GoalChangeTests`, `GoalProgressTests`, `goals.spec.ts` (2/2), `goal-change.spec.ts` (1/1), `goal-progress.spec.ts` (1/1), and `goal-edit.spec.ts` (1/1 standalone after 6-worker contention timeout on offline banner).
- `L2-002` and `L2-003` are `Implemented`.
