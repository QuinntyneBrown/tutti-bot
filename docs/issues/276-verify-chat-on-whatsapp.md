# 276 Verify chat on WhatsApp journey end to end

**Status:** Completed

**Type:** Slice

**Journey:** Chat on WhatsApp

**Effort:** 0.25

## Goal

Audit and verify the `Chat on WhatsApp` journey against its linked L2 acceptance criteria and automated Host and Playwright E2E test suites using the fake sidecar.

## Links

- [L2-045](../specs/L2.md#l2-045-route-messages)
- [L2-047](../specs/L2.md#l2-047-whatsapp-approvals)

## Acceptance criteria

- [x] L2-045, L2-047 AC1/2 — Messages route between WhatsApp and the UI, default bot replies appear in both channels, and undelivered messages remain visible with failure state (`WhatsAppInboundTests`, `DeliveryTests`, `whatsapp-chat.spec.ts`, `undelivered.spec.ts`).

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

- Verified `WhatsAppInboundTests`, `DeliveryTests` (56/56 Batch C Host run), `whatsapp-chat.spec.ts` (1/1), and `undelivered.spec.ts` (1/1).
- `L2-045` and `L2-047` are `Implemented` (verified via fake sidecar; no real WhatsApp traffic per `AGENTS.md`).
