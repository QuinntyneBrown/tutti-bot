# Let Tutti hold schedules and workflows

An illustrated example for Tutti Bot owners. Your bot owes you a report every Monday.

## What to check
Check which client owns the schedule.

## Walkthrough
- Check the grant — The host checks two permissions. One covers schedules. One covers workflows.
- With permission — The coordinator can register work with Tutti. The test double shows how this will work.
- Without permission — The host keeps track locally. It skips the native write entirely.

These synthetic examples use diagrams and captions. No live action is performed.

[Run sheet](run-sheet.md) · [Slides](slides.html) · [Transcript](script.md)

## Sources
- docs/architecture.md
- docs/journeys.md
- docs/issues/219-exercise-scoped-native-scheduling-and-local-fallback-with-doubles.md
- docs/issues/230-settings-and-engine-capabilities.md
- docs/issues/249-native-engine-schedules-and-workflows-client.md
- docs/issues/250-native-schedule-workflow-coordinator-parity.md
