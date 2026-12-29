# 263 Verify send an email journey end to end

**Status:** Completed

**Type:** Slice

**Journey:** Send an email

**Effort:** 0.25

## Goal

Audit and verify the `Send an email` journey against its linked L2 acceptance criteria and automated Host and Playwright E2E test suites.

## Links

- [L2-039](../specs/L2.md#l2-039-outside-actions-and-local-jobs)
- [L2-048](../specs/L2.md#l2-048-email)

## Acceptance criteria

- [x] L2-039 AC1, AC2 — Approved email sends match the approved content exactly; unsupported actions are refused (`EmailSendTests`).
- [x] L2-048 — Email settings keep passwords only in the credential store, test the saved account, retain refused values, and report untrusted certificates without sending (`EmailSettingsTests`, `email-settings.spec.ts`).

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

- Verified `EmailSendTests` and `EmailSettingsTests` (included in 62/62 Batch A Host run) and `email-settings.spec.ts` (2/2).
- `L2-039` and `L2-048` are `Implemented`.
