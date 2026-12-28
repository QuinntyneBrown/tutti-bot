# 191 Return one approval to concurrent retry callers

**Status:** Completed

**Type:** Slice

**Journey:** Settle an unclear outcome

**Effort:** 0.25

## Goal

Every caller asking to retry the same uncertain email receives the same waiting request.

## Links

- [L2-038](../specs/L2.md#l2-038-unclear-outcomes-are-not-repeated)
- [Retry design](../detailed-designs/actions/execute-actions/README.md)

## Acceptance criteria

- [x] Three simultaneous requests share one approval and send no second email.
- [x] A completed send still returns 404 on retry.
- [x] Run npm test including SendAgainTests.

## Notes

Existing requirements, journey and design apply. Steps 3–5 are N/A because this changes only the host. The concurrent acceptance test returned HTTP 404 before the fix.
