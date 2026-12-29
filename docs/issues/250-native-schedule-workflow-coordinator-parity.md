# 250 Add native schedule and workflow coordinator with fallback parity

**Status:** Completed

**Type:** Slice

**Journey:** Let Tutti hold schedules and workflows

**Effort:** 0.5

## Goal

Add `NativeScheduleCoordinator` behind `IEngineClient` so schedules and workflows run natively on Tutti when granted, fall back to local tracking when permissions are absent, and strictly control only items created by this host instance.

## Links

- [L2-032](../specs/L2.md#l2-032-native-workflows-and-schedules)
- [engine/follow-jobs design](../detailed-designs/engine/follow-jobs/README.md)

## Acceptance criteria

- [x] L2-032 AC1 — Given a test double with schedule and workflow permissions, when `NativeScheduleCoordinator` registers and removes items, then it delegates to Tutti and tracks them natively.
- [x] L2-032 AC2 — Given a client without those permissions, when `NativeScheduleCoordinator` runs, then it falls back to local tracking without calling native write routes.
- [x] L2-032 AC3 — Given an external schedule or workflow ID not created by this host, when removal is requested, then it refuses and leaves the external item untouched.

## Definition of done

- [x] Check requirements and trace coverage.
- [x] Verify journey mapping.
- [x] Check affected Magic Patterns states — N/A: backend coordinator.
- [x] Check HTML mocks in both themes — N/A: backend coordinator.
- [x] Verify component and token reuse — N/A: backend coordinator.
- [x] Review detailed design.
- [x] Write acceptance tests and run test suite.
- [x] Update requirements, issue and epic.

## Notes

- Verified `NativeSchedulesParityTests` (1/1 passed), `TuttiBot.Architecture.Tests` (39/39 passed), and `npm run check:designs`.
- `L2-032` marked `Implemented`.
