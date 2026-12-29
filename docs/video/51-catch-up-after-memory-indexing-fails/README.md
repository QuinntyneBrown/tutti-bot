# Catch up after memory indexing fails

An illustrated example for Tutti Bot owners. You remember writing a message yesterday.

## What to check
Repeat your search after catch up.

## Walkthrough
- Two separate steps — The bot saves the message as it arrives. A local model helps make it searchable.
- While the model is down — Messages wait for indexing. Check the delayed count to see the backlog.
- When the model returns — The host can index the waiting messages. Watch the count fall before trying again.

These synthetic examples use narrated slides. No live action is performed.

[Run sheet](run-sheet.md) · [Slides](slides.html) · [Transcript](script.md)

## Sources
- docs/architecture.md
- docs/journeys.md
- docs/issues/211-recover-deferred-indexing-and-surface-incomplete-recall.md
