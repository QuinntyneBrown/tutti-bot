# 232 Release the research result while the host is stopped

**Status:** Completed

**Type:** Slice

**Journey:** Get a job's result

**Effort:** 0.25

## Goal

Reproduce a result arriving during downtime regardless of how quickly a fake job finishes.

## Links

- [L2-030 and L2-061](../specs/L2.md)
- [Job tracking](../detailed-designs/engine/follow-jobs/README.md)

## Acceptance criteria

- [x] Hold only the synthetic research job until the first host has stopped.
- [x] Require one answer, including after a second restart, and exactly three jobs.

## Notes

The original test intermittently saw two actions before the first poll. Keep the existing assertions, requirements, journey and design. Steps 3–5 are N/A for test setup.
