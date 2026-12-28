# 193 Match checks to the platform and test clock

**Status:** Completed

**Type:** Slice

**Journey:** Get research at set times

**Effort:** 0.25

## Goal

Exercise the same settings and scheduling requirements on a Mac outside UTC as on a UTC runner.

## Links

- [L2-005, L2-008, L2-026, L2-051](../specs/L2.md)
- [Browser journeys](../detailed-designs/browser-journeys.md)

## Acceptance criteria

- [x] The credential store name must match the host operating system exactly.
- [x] Research due one hour ahead on the fake clock must appear after advancing 3,700 seconds.

- [x] Advance the watch test clock until the heartbeat sees the new bot, and require exactly one check before the next daily interval.

## Notes

Existing requirements, journey and design apply. Steps 3–5 are N/A for test fixtures. The Linux label assertion and local-time scheduling both failed on macOS in Eastern time. The watch test timed out when the host first saw the bot after the only clock advance.
