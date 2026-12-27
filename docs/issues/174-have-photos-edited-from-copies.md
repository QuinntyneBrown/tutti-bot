# 174 Have photos edited from copies

**Status:** Open

**Type:** Slice

**Journey:** Have photos edited

**Effort:** 1

## Goal

A photo job works on copies and the originals are compared afterwards.

## Links

- Parent epic [045 — Have photos edited](045-have-photos-edited.md).
- Depends on [134](134-choose-watched-folders.md).
- Requirements: [L2](../specs/L2.md) L2-039 AC4; L2-051 AC1.
- Design: [design: actions/execute-actions](../detailed-designs/actions/execute-actions/README.md), [ADR 0017](../adr/0017-research-limits.md).
- Mocks: [approvals/photo](../mocks/pages/approvals/photo.html), [dialog job-drawer/photo-changed](../mocks/dialogs/job-drawer/photo-changed.html), [dialog job-drawer/photo-done](../mocks/dialogs/job-drawer/photo-done.html).

## Files likely to change

- `src/TuttiBot.Application/Photos/PhotosEditKind.cs` (new)
- `src/TuttiBot.Application/Photos/PhotosEditHandler.cs` (new)
- `src/TuttiBot.Application/Photos/PhotosResultHandler.cs` (new)
- `src/TuttiBot.Application/Photos/OriginalsCheck.cs` (new)
- `src/TuttiBot.Application/Photos/PhotosModule.cs` (new)
- `tests/TuttiBot.Host.Tests/PhotosTests.cs` (new)
- `tests/e2e/journeys/photos.spec.ts` (new)

## Acceptance test to write first

- File: `tests/TuttiBot.Host.Tests/PhotosTests.cs`
- Test: `A_changed_original_is_reported`
- Expected failure before the change: there is no handler.

## Cases

- Page objects: none; checked at the code or host boundary.
- Success: New files are reported and originals match.
- Failure: From untrusted text the job asks first.
- Recovery: A restart reports once.

## Acceptance criteria

- [ ] The test above was seen to fail for that reason and now passes.
- [ ] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [ ] L2-039 AC4: Given `photos.edit` runs, when it is sent, then the job is given copies of the files; when it ends, then the host compares the originals' hashes, reports any change to the owner and reports the new files.
- [ ] L2-051 AC1 (unrestricted): Given any such job, when sent, then `requiredCapabilities` holds the matching `agent:` capability.
- [ ] The screen matches the named mock states and passes the accessibility check in both themes.
- [ ] `npm ci` and `npm test` pass.
- [ ] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
