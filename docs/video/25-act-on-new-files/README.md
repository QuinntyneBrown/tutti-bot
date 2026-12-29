# 25 · Act on new files

For Tutti Bot owners. What happens if a scan arrives while the bot is offline?

[Watch](25-act-on-new-files.mp4) · [Audio](25-act-on-new-files.mp3) · [Slides](slides.html) · [Transcript](script.md) · [Run sheet](run-sheet.md)

## What to check

Check for a single wake-up for that file.

## On screen

Animated diagrams and synthetic examples illustrate the following steps. The film performs no live actions.

- Choose a folder
- Wait for a stable file
- When a scan seems missing

## Sources

- [269-verify-act-on-new-files.md](../../../docs/issues/269-verify-act-on-new-files.md)
- [NewFileTests.cs](../../../tests/TuttiBot.Host.Tests/NewFileTests.cs)
- [folders.spec.ts](../../../tests/e2e/journeys/folders.spec.ts)
- [NewFileCheck.cs](../../../src/TuttiBot.Application/Changes/NewFileCheck.cs)
