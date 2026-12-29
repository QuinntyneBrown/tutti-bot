# 275 Verify set up WhatsApp journey end to end

**Status:** Completed

**Type:** Slice

**Journey:** Set up WhatsApp

**Effort:** 0.25

## Goal

Audit and verify the `Set up WhatsApp` journey against its linked L2 acceptance criteria and automated Host and Playwright E2E test suites using the fake sidecar.

## Links

- [L2-046](../specs/L2.md#l2-046-whatsapp-sidecar)

## Acceptance criteria

- [x] L2-046 — Pairing shows QR code, connects via fake sidecar, rejects invalid numbers, replaces expired codes, handles sidecar restarts, and surfaces disconnect notices (`WhatsAppPairingTests`, `SidecarTests`, `pairing.spec.ts`).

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

- Verified `WhatsAppPairingTests`, `SidecarTests` (56/56 Batch C Host run), and `pairing.spec.ts` (5/5).
- `L2-046` is `Implemented` (tested against the fake sidecar per `AGENTS.md`).
