# 192 Keep the comparison running during the deletion test

**Status:** Completed

**Type:** Slice

**Journey:** Delete a memory

**Effort:** 0.25

## Goal

Exercise deletion during a comparison even when the fake agent finishes immediately.

## Links

- [L2-022](../specs/L2.md#l2-022-delete-memories)
- [Memory design](../detailed-designs/memory/recall-and-manage/README.md)

## Acceptance criteria

- [x] Hold only comparison jobs before extraction starts and wait for acceptance.
- [x] Run npm test including DeletedMemoryTests with every original assertion.

## Notes

Existing requirements, journey and design apply. Steps 3–5 are N/A for test setup. The original test failed at the unextracted message check in the full and focused runs.
