# 207 Isolate photo inputs and preserve originals

**Status:** Open

**Type:** Slice

**Journey:** Have photos edited

**Effort:** 2

## Goal

Isolate photo inputs and preserve originals.

## Links

- Parent epic [228 Controlled actions](228-controlled-actions.md)
- [L2-039](../specs/L2.md#l2-039-the-host-performs-outside-actions) and [design](../detailed-designs/actions/execute-actions/README.md)
- [L2-051](../specs/L2.md#l2-051-restricted-profiles-for-models-that-read-untrusted-text) and [design](../detailed-designs/actions/contain-untrusted-content/README.md)

## Acceptance criteria

- [ ] L2-039 AC4 — Given `photos.edit` runs, when it is sent, then the job is given copies of the files; when it ends, then the host compares the originals' hashes, reports any change to the owner and reports the new files.
- [ ] L2-051 AC1 — Given any such job, when sent, then `requiredCapabilities` holds the matching `agent:` capability.

## Definition of done

- [ ] Check requirements and trace coverage.
- [ ] Verify journey mapping.
- [ ] Check affected Magic Patterns states.
- [ ] Check HTML mocks in both themes.
- [ ] Verify component and token reuse.
- [ ] Review detailed design.
- [ ] Demonstrate a failing acceptance test, implement and run npm test.
- [ ] Update requirements, issue and epic.

## Notes

Use isolated doubles and synthetic data. Document any inapplicable steps here.
