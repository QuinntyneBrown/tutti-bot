# 266 Verify restore a signed-out or limited agent journey end to end

**Status:** Completed

**Type:** Slice

**Journey:** Restore a signed-out or limited agent

**Effort:** 0.25

## Goal

Audit and verify the `Restore a signed-out or limited agent` journey against its linked L2 acceptance criteria and automated Host and Playwright E2E test suites.

## Links

- [L2-059](../specs/L2.md#l2-059-failure-agent-cli-is-signed-out-or-at-its-limit)

## Acceptance criteria

- [x] L2-059 — Signed-out and limited agents display Tutti's reason, pause proactive work, and automatically resume when restored or past the limit time (`AgentStateTests`, `agent-state.spec.ts`).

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

- Verified `AgentStateTests` (included in 62/62 Batch A Host run) and `agent-state.spec.ts` (2/2).
- `L2-059` is `Implemented`.
