# 211 Recover deferred indexing and surface incomplete recall

**Status:** Open

**Type:** Slice

**Journey:** Catch up after memory indexing fails

**Effort:** 3

## Goal

Recover deferred indexing and surface incomplete recall.

## Links

- Parent epic [229 Recovery and lifecycle](229-recovery-and-lifecycle.md)
- [L2-015](../specs/L2.md#l2-015-save-every-message) and [design](../detailed-designs/memory/remember/README.md)
- [L2-018](../specs/L2.md#l2-018-store-memories-with-local-vectors) and [design](../detailed-designs/memory/remember/README.md)
- [L2-019](../specs/L2.md#l2-019-recall-before-the-model-is-called) and [design](../detailed-designs/memory/recall-and-manage/README.md)
- [L2-021](../specs/L2.md#l2-021-view-and-correct-memories) and [design](../detailed-designs/memory/recall-and-manage/README.md)
- [L2-064](../specs/L2.md#l2-064-failure-embedding-model-unavailable) and [design](../detailed-designs/memory/remember/README.md)
- [L2-072](../specs/L2.md#l2-072-the-tests-that-matter-most) and [design](../detailed-designs/platform/verification/README.md)

## Acceptance criteria

- [ ] L2-015 AC1 — Given any chat or WhatsApp message from the owner or a bot reply, when it happens, then it is stored with bot, conversation, sender, channel and time.
- [ ] L2-015 AC2 — Given the embedding model is unavailable, when a message arrives, then it is saved and marked for later indexing.
- [ ] L2-018 AC3 — Given the model file's digest does not match, when the host starts, then the model is not loaded and indexing is reported unavailable.
- [ ] L2-019 AC3 — Given the embedding model is unavailable, when a step runs, then it runs without recalled memories and the UI shows that recall is unavailable.
- [ ] L2-021 AC3 — Given the embedding model is unavailable, when the owner corrects a memory, then the old vector is removed and the memory is indexed later.
- [ ] L2-064 AC1 — Given the model cannot load, when messages arrive, then they are saved and chat still works.
- [ ] L2-064 AC2 — Given the model becomes available, when the indexer runs, then every pending message and memory is indexed once.
- [ ] L2-064 AC3 — Given the outage, when the UI is opened, then it says indexing is delayed and how many items wait.
- [ ] L2-064 AC4 — Given viewport widths of 360 (XS), 576 (SM), 768 (MD), 992 (LG) and 1200 px (XL), when the owner uses the screens for this behaviour, then the page does not scroll sideways and every control is visible, unclipped and operable.
- [ ] L2-072 AC3 — Given each of the six rows of the failure table, when its test runs, then the stated behaviour is observed.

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
