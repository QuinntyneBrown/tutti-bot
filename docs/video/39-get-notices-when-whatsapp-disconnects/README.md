# 39 · Get notices when WhatsApp disconnects

For Tutti Bot owners. Where does a notice go when your phone stops getting updates?

[Watch](39-get-notices-when-whatsapp-disconnects.mp4) · [Audio](39-get-notices-when-whatsapp-disconnects.mp3) · [Slides](slides.html) · [Transcript](script.md) · [Run sheet](run-sheet.md)

## What to check

A notice already emailed should arrive only once.

## On screen

Animated diagrams and synthetic examples illustrate the following steps. The film performs no live actions.

- Find the gap
- One notice, two possible routes
- If both routes fail

## Sources

- [196-keep-notices-available-through-a-sidecar-outage.md](../../../docs/issues/196-keep-notices-available-through-a-sidecar-outage.md)
- [undelivered.spec.ts](../../../tests/e2e/journeys/undelivered.spec.ts)
- [pairing.spec.ts](../../../tests/e2e/journeys/pairing.spec.ts)
- [WhatsAppState.cs](../../../src/TuttiBot.Application/Channels/WhatsAppState.cs)
