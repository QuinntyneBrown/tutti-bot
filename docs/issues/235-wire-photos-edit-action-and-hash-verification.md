# 235 Wire photos.edit action kind, staging copies, and hash verification

**Status:** Completed

**Type:** Slice

**Journey:** Have photos edited

**Effort:** 0.5

## Goal

Wire `photos.edit` into `ActionGate` and `EngineSender` so photo jobs receive only isolated copies from watched folders, and on completion the host verifies original SHA-256 hashes and reports both new files and any changed originals.

## Links

- [L2-039](../specs/L2.md#l2-039-the-host-performs-outside-actions)
- [L2-028](../specs/L2.md#l2-028-create-jobs)
- [execute-actions design](../detailed-designs/actions/execute-actions/README.md)

## Acceptance criteria

- [x] L2-039 AC4 — Given `photos.edit` runs with files in a watched folder, when it is sent, then the `Photo` job (`localOnly: true`) is given copies of the files in an isolated staging folder and not the original paths.
- [x] Given the job ends, when originals are untouched, then the host reports the new files created in staging.
- [x] Given an original file was modified while the job ran, when the job ends, then the host reports the changed original to the owner.
- [x] Files outside watched folders are rejected before running.

## Definition of done

- [x] Check requirements and trace coverage.
- [x] Verify journey mapping.
- [ ] Check affected Magic Patterns states — N/A: backend action and host chat notice only.
- [ ] Check HTML mocks in both themes — N/A: no UI change.
- [ ] Verify component and token reuse — N/A: no UI change.
- [x] Review detailed design.
- [x] Demonstrate a failing acceptance test, implement and run npm test.
- [x] Update requirements, issue and epic.

## Notes

Reuses existing `PhotoStagingService`. Staging manifest is written beside the staging folder so the staging directory holds only staged input copies and job outputs.

Verified: `PhotosEditTests` (2/2), `TuttiBot.Architecture.Tests` (39/39), `TuttiBot.Application.Tests` (57/57).
