# 135 Wake a bot when a new file settles

**Status:** Open

**Type:** Slice

**Journey:** Act on new files

**Effort:** 1

## Goal

A new file in a watched folder raises one wake-up, found by the watcher or the next heartbeat.

## Links

- Parent epic [025 — Act on new files](025-act-on-new-files.md).
- Depends on [134](134-choose-watched-folders.md).
- Requirements: [L2](../specs/L2.md) L2-005 AC3; L2-006 AC1, AC3, AC4.
- Design: [design: wake-cycle/detect-changes](../detailed-designs/wake-cycle/detect-changes/README.md).
- Mocks: none named; this item adds no new screen state.

## Files likely to change

- `src/TuttiBot.Application/Changes/NewFileCheck.cs` (new)
- `src/TuttiBot.Application/Changes/ISeenFileStore.cs` (new)
- `src/TuttiBot.Infrastructure/Data/SqliteSeenFileStore.cs` (new)
- `src/TuttiBot.Infrastructure/Data/SqliteSeenFileStoreModule.cs` (new)
- `src/TuttiBot.Application/Changes/ChangesModule.cs`
- `src/TuttiBot.Host/Background/FolderWatcher.cs` (new)
- `src/TuttiBot.Host/Background/FolderWatcherModule.cs` (new)
- `tests/TuttiBot.Host.Tests/NewFileTests.cs` (new)

## Acceptance test to write first

- File: `tests/TuttiBot.Host.Tests/NewFileTests.cs`
- Test: `A_settled_file_wakes_the_bot_once_within_2_s`
- Expected failure before the change: no watcher exists.

## Cases

- Page objects: none; checked at the code or host boundary.
- Success: The file is named once after its size and time hold.
- Failure: A link resolving outside the folder is ignored and logged.
- Recovery: Files added while stopped are found at the next heartbeat.

## Acceptance criteria

- [ ] The test above was seen to fail for that reason and now passes.
- [ ] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [ ] L2-005 AC3: Given a new file in a watched folder, when its size and time are unchanged across two looks, then one change names it.
- [ ] L2-006 AC1: Given a watched folder, when a file is added, then a wake-up for that bot is saved within 2 s of the file settling.
- [ ] L2-006 AC3: Given a folder watcher loses events or restarts, when the next heartbeat runs, then files added meanwhile are found.
- [ ] L2-006 AC4: Given a path or link that resolves outside the watched folder, when it appears, then it is ignored and logged.
- [ ] `npm ci` and `npm test` pass.
- [ ] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
