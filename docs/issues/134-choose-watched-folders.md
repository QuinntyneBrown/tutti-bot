# 134 Choose watched folders

**Status:** Open

**Type:** Slice

**Journey:** Act on new files

**Effort:** 1

## Goal

The owner adds and removes a bot's watched folders on Limits.

## Links

- Parent epic [025 — Act on new files](025-act-on-new-files.md).
- Depends on [102](102-research-at-set-times.md), [112](112-keep-data-on-this-computer-and-load-nothing-from-elsewhere.md).
- Requirements: [L2](../specs/L2.md) L2-006 AC4.
- Design: [design: wake-cycle/detect-changes](../detailed-designs/wake-cycle/detect-changes/README.md).
- Mocks: [limits/default](../mocks/pages/limits/default.html), [limits/folder-invalid](../mocks/pages/limits/folder-invalid.html), [limits/no-folders](../mocks/pages/limits/no-folders.html).

## Files likely to change

- `src/TuttiBot.Host/Features/Limits/FolderEndpoints.cs` (new)
- `src/TuttiBot.Application/Changes/WatchedFolderService.cs` (new)
- `src/TuttiBot.Infrastructure/Data/SqliteWatchedFolderStore.cs` (new)
- `src/TuttiBot.Infrastructure/Data/SqliteWatchedFolderStoreModule.cs` (new)
- `src/tutti-bot-web/projects/app/src/app/features/limits/limits-page/limits-page.ts`
- `src/tutti-bot-web/projects/app/src/app/features/limits/limits-page/limits-page.html`
- `src/tutti-bot-web/projects/app/src/app/features/limits/limits-page/limits-page.scss`
- `src/tutti-bot-web/projects/app/src/app/features/limits/add-folder-dialog/add-folder-dialog.ts` (new)
- `src/tutti-bot-web/projects/app/src/app/features/limits/add-folder-dialog/add-folder-dialog.html` (new)
- `src/tutti-bot-web/projects/app/src/app/features/limits/add-folder-dialog/add-folder-dialog.scss` (new)
- `src/tutti-bot-web/projects/app/src/app/features/limits/folders-api.ts` (new)
- `tests/e2e/pages/limits-page.ts`
- `tests/TuttiBot.Host.Tests/FolderSettingsTests.cs` (new)
- `tests/e2e/journeys/folders.spec.ts` (new)

## Acceptance test to write first

- File: `tests/TuttiBot.Host.Tests/FolderSettingsTests.cs`
- Test: `A_missing_folder_or_the_data_folder_is_refused`
- Expected failure before the change: there is no route.

## Cases

- Page objects: `limits-page.ts`.
- Success: `LimitsPage.addFolder()` lists the folder.
- Failure: A missing path, a link out or the data folder is refused.
- Recovery: A failed add keeps the dialog text.

## Acceptance criteria

- [ ] The test above was seen to fail for that reason and now passes.
- [ ] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [ ] L2-006 AC4 (validation): Given a path or link that resolves outside the watched folder, when it appears, then it is ignored and logged.
- [ ] The screen matches the named mock states and passes the accessibility check in both themes.
- [ ] `npm ci` and `npm test` pass.
- [ ] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
