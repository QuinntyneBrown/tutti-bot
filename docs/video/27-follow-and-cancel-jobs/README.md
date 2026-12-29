# 27 · Follow and cancel jobs

For Tutti Bot owners. Can you stop a running job without losing track of its files?

[Watch](27-follow-and-cancel-jobs.mp4) · [Audio](27-follow-and-cancel-jobs.mp3) · [Slides](slides.html) · [Transcript](script.md) · [Run sheet](run-sheet.md)

## What to check

Check that the same row now says Cancelled.

## On screen

Animated diagrams and synthetic examples illustrate the following steps. The film performs no live actions.

- Find the running job
- Choose what happens next
- Wait for confirmation

## Sources

- [cancel.spec.ts](../../../tests/e2e/journeys/cancel.spec.ts)
- [jobs-page.ts](../../../tests/e2e/pages/jobs-page.ts)
- [JobEndpoints.cs](../../../src/TuttiBot.Host/Features/Jobs/JobEndpoints.cs)
