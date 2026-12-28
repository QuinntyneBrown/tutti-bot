# 205 Retain redacted diagnostic events for fourteen days

**Status:** Completed

**Type:** Slice

**Journey:** Check Tutti Bot's health

**Effort:** 1

## Goal

Retain redacted diagnostic events for fourteen days.

## Links

- Parent epic [227 Bot operation and diagnostics](227-bot-operation-and-diagnostics.md)
- [L2-075](../specs/L2.md#l2-075-health-and-diagnostic-logs) and [design](../detailed-designs/platform/data-store/README.md)

## Acceptance criteria

- [x] L2-075 AC2 — Given any log entry, when written, then it has time, level and, where they apply, bot, wake-up, action and job IDs, and no secret, message text or memory text.
- [x] L2-075 AC3 — Given 14 days, when logs roll, then older diagnostic logs are removed while the action log is kept.

## Definition of done

- [x] Check requirements and trace coverage.
- [x] Verify journey mapping.
- [x] Check affected Magic Patterns states. (N/A — backend slice; displayed in 204.)
- [x] Check HTML mocks in both themes. (N/A — backend slice; displayed in 204.)
- [x] Verify component and token reuse. (N/A — backend slice; displayed in 204.)
- [x] Review detailed design.
- [x] Demonstrate a failing acceptance test, implement and run npm test.
- [x] Update requirements, issue and epic.

## Notes

Implemented `0025_diagnostic_logs.sql`, `DiagnosticLogEntry`, `IDiagnosticLogStore`, `SqliteDiagnosticLogStore`, and `DiagnosticLogEndpoints`. Verified by `DiagnosticLogsTests`.
