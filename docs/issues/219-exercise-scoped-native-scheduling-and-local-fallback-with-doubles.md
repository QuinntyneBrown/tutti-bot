# 219 Exercise scoped native scheduling and local fallback with doubles

**Status:** Completed

**Type:** Slice

**Journey:** Let Tutti hold schedules and workflows

**Effort:** 2

## Goal

Exercise scoped native scheduling and local fallback with doubles.

## Links

- Parent epic [230 Settings and engine capabilities](230-settings-and-engine-capabilities.md)
- [L2-032](../specs/L2.md#l2-032-native-workflows-and-schedules) and [design](../detailed-designs/engine/follow-jobs/README.md)

## Acceptance criteria

- [x] L2-032 AC1 — Given a test double that offers the permission, when a linked action or schedule runs with the native implementation, then bot behaviour matches the linking implementation.
- [x] L2-032 AC2 — Given a client without the permission, when the host runs, then it links jobs and keeps schedules itself.
- [x] L2-032 AC3 — Given the native implementation, when it controls work, then it touches only workflows and schedules it created.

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

Use isolated doubles and synthetic data. Document any inapplicable steps here.
