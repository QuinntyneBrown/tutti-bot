# 245 Add Jobs UI controls to resolve uncertain sends

**Status:** Completed

**Type:** Slice

**Journey:** Follow and cancel jobs

**Effort:** 0.5

## Goal

Surface explicit "Send again" and "Do not send" controls in the Jobs drawer when an `Unknown` request has waited more than 7 days with no matching job ID.

## Links

- [L2-029](../specs/L2.md#l2-029-create-each-job-once)
- [L2-030](../specs/L2.md#l2-030-follow-jobs)
- [follow-jobs design](../detailed-designs/engine/follow-jobs/README.md)

## Acceptance criteria

- [x] L2-029 AC4 — Given an `Unknown` job send older than 7 days, when the owner opens it in `/jobs`, then the drawer explains the uncertainty and offers "Send again" and "Do not send".
- [x] Choosing "Do not send" calls `POST /api/work/{id}/abandon` and marks it cancelled; choosing "Send again" calls `POST /api/work/{id}/resend` and queues a new request.
- [x] Controls are accessible and pass `expectAccessible` in both themes.

## Definition of done

- [x] Check requirements and trace coverage.
- [x] Verify journey mapping.
- [x] Check affected Magic Patterns states — uses existing `<tutti-drawer>`, `<tutti-inline-message>`, and `<button tutti-button>`.
- [x] Check HTML mocks in both themes.
- [x] Verify component and token reuse — `@tutti/components` tokens only.
- [x] Review detailed design.
- [x] Demonstrate a failing acceptance test, implement and run npm test.
- [x] Update requirements, issue and epic.

## Notes

Reuses `POST /api/work/{id}/resend` and `POST /api/work/{id}/abandon` added in #244.

Verified: style lint (3/3), `build:journeys`, `TuttiBot.Architecture.Tests` (39/39), and Playwright E2E `uncertain-send.spec.ts` (1/1), `job-detail.spec.ts` (3/3), & `cancel.spec.ts` (1/1).
