# 204 Show service health and reply timings

**Status:** Completed

**Type:** Slice

**Journey:** Check Tutti Bot's health

**Effort:** 2

## Goal

Show service health and reply timings.

## Links

- Parent epic [227 Bot operation and diagnostics](227-bot-operation-and-diagnostics.md)
- [L2-070](../specs/L2.md#l2-070-measure-the-chat-reply-delay) and [design](../detailed-designs/chat/chat-with-a-bot/README.md)
- [L2-075](../specs/L2.md#l2-075-health-and-diagnostic-logs) and [design](../detailed-designs/platform/data-store/README.md)

## Acceptance criteria

- [x] L2-070 AC3 — Given recorded replies, when the owner opens diagnostics, then median and 95th percentile are shown against the targets of 20 s and 60 s.
- [x] L2-070 AC4 — Given no real Tutti measurement exists, when results are reported, then the delay is stated as unmeasured.
- [x] L2-070 AC5 — Given viewport widths of 360 (XS), 576 (SM), 768 (MD), 992 (LG) and 1200 px (XL), when the owner uses the screens for this behaviour, then the page does not scroll sideways and every control is visible, unclipped and operable.
- [x] L2-075 AC1 — Given each dependency is up or down, when the health screen is opened, then its state and last check time are shown.
- [x] L2-075 AC4 — Given viewport widths of 360 (XS), 576 (SM), 768 (MD), 992 (LG) and 1200 px (XL), when the owner uses the screens for this behaviour, then the page does not scroll sideways and every control is visible, unclipped and operable.

## Definition of done

- [x] Check requirements and trace coverage.
- [x] Verify journey mapping.
- [x] Check affected Magic Patterns states.
- [x] Check HTML mocks in both themes.
- [x] Verify component and token reuse.
- [x] Review detailed design.
- [x] Demonstrate a failing acceptance test, implement and run npm test.
- [x] Update requirements, issue and epic.

## Notes

Replaced placeholder `HealthPage` using `@tutti/components` and BEM tokens, verified by `tests/e2e/journeys/health.spec.ts`.
