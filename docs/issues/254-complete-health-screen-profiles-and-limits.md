# 254 Show profiles and limits on Health screen and verify health E2E

**Status:** Completed

**Type:** Slice

**Journey:** Check Tutti Bot's health

**Effort:** 0.5

## Goal

Extend `/api/health` and the Health page to display restricted profile containment status, aggregate daily call limits and usage, and check timestamps alongside Database, Tutti engine, WhatsApp, and Memory indexing, and expand `tests/e2e/journeys/health.spec.ts`.

## Links

- [L2-075](../specs/L2.md#l2-075-health-and-diagnostic-logs)
- [L2-070](../specs/L2.md#l2-070-measure-the-chat-reply-delay)
- [L2-041](../specs/L2.md#l2-041-screens-and-navigation)
- [L2-069](../specs/L2.md#l2-069-ui-performance)

## Acceptance criteria

- [x] L2-075 AC1 — Health screen shows state and check time for Database, Tutti engine, WhatsApp, Memory indexing, Restricted profiles, and Daily limits.
- [x] L2-075 AC4 — Health screen fits all viewport widths without sideways scroll and passes WCAG 2.2 AA.
- [x] L2-070 AC3-5 — Reply timings display recorded counts, median/p95 against 20 s / 60 s targets, and unmeasured state when no real Tutti measurement exists.

## Definition of done

- [x] Check requirements and trace coverage.
- [x] Verify journey mapping.
- [x] Check affected Magic Patterns states — uses existing Health card and fact rows.
- [x] Check HTML mocks in both themes — reuses existing `tutti-fact` and `tutti-inline-status`.
- [x] Verify component and token reuse.
- [x] Review detailed design.
- [x] Update Health endpoint, UI, and tests and run verification.
- [x] Update requirements, issue and epic.

## Notes

- Verified `check-app-styles.test.mjs` (3/3), `npm run build:journeys`, `TuttiBot.Architecture.Tests` (39/39), `health.spec.ts` (1/1), `deferred-indexing.spec.ts` (1/1), and `responsive-reflow.spec.ts` (2/2, stabilized stacking assertion with `expect.poll`).
- `L2-041`, `L2-069`, `L2-070` (with AC4 live Tutti note per `AGENTS.md`), and `L2-075` marked `Implemented`.
