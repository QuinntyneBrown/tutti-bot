# 249 Add native schedules and workflows support behind IEngineClient

**Status:** Completed

**Type:** Slice

**Journey:** Let Tutti hold schedules and workflows

**Effort:** 0.5

## Goal

Extend `IEngineClient`, `TuttiEngineClient`, `GatedEngineClient`, and the Tutti test double with opt-in native schedule and workflow capability discovery and client-owned CRUD routes, enforcing strict ownership isolation.

## Links

- [L2-032](../specs/L2.md#l2-032-native-workflows-and-schedules)
- [engine/follow-jobs design](../detailed-designs/engine/follow-jobs/README.md)

## Acceptance criteria

- [x] L2-032 AC1 — Given the test double grants schedule/workflow permissions, when `IEngineClient` calls native schedule and workflow methods, then they succeed and return the client's entries.
- [x] L2-032 AC2 — Given the client does not have the permission, when inspected, then `EngineClientInfo` reports `CanManageSchedules = false` / `CanManageWorkflows = false` and write calls are refused with `403`.
- [x] L2-032 AC3 — Given schedules or workflows created by another client, when listing or deleting, then only items created by this client are visible or deletable.

## Definition of done

- [x] Check requirements and trace coverage.
- [x] Verify journey mapping.
- [x] Check affected Magic Patterns states — N/A: client API and test double.
- [x] Check HTML mocks in both themes — N/A: client API and test double.
- [x] Verify component and token reuse — N/A: client API and test double.
- [x] Review detailed design.
- [x] Write acceptance tests and run test suite.
- [x] Update requirements, issue and epic.

## Notes

- Verified `node --test tools/tests/*.test.mjs` (54/54 passed), `NativeEngineCapabilitiesTests` (2/2 passed), and `TuttiBot.Architecture.Tests` (39/39 passed).
