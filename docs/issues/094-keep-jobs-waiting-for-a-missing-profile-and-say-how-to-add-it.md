# 094 Keep jobs waiting for a missing profile and say how to add it

**Status:** Completed

**Type:** Slice

**Journey:** Set up restricted agent profiles

**Effort:** 0.5

## Goal

A job that lacks its restricted profile waits with its requirement kept, and the owner sees the instructions.

## Links

- Parent epic [009 — Set up restricted agent profiles](009-set-up-restricted-agent-profiles.md).
- Depends on [089](089-say-within-ten-seconds-that-the-host-stopped.md).
- Requirements: [L2](../specs/L2.md) L2-051 AC2.
- Design: [design: actions/contain-untrusted-content](../detailed-designs/actions/contain-untrusted-content/README.md), [ADR 0017](../adr/0017-research-limits.md).
- Mocks: [chat/profile-missing](../mocks/pages/chat/profile-missing.html), [bots/profile-missing](../mocks/pages/bots/profile-missing.html), [jobs/profile-missing](../mocks/pages/jobs/profile-missing.html), [notice system-banner/warning](../mocks/notifications/system-banner/warning.html), [notice system-banner/info](../mocks/notifications/system-banner/info.html).

## Files likely to change

- `src/TuttiBot.Application/Status/ProfileStatus.cs` (new)
- `src/TuttiBot.Application/Status/IStatusSource.cs` (new)
- `src/TuttiBot.Host/Features/Status/StatusEndpoints.cs` (new)
- `src/tutti-bot-web/projects/app/src/app/shell/system-banners/system-banners.ts` (new)
- `src/tutti-bot-web/projects/app/src/app/shell/system-banners/system-banners.html` (new)
- `src/tutti-bot-web/projects/app/src/app/shell/system-banners/system-banners.scss` (new)
- `src/tutti-bot-web/projects/app/src/app/core/status/system-status.ts` (new)
- `src/tutti-bot-web/projects/app/src/app/shell/shell.html`
- `src/tutti-bot-web/projects/app/src/app/shell/shell.ts`
- `tests/e2e/pages/shell-page.ts`
- `tests/e2e/journeys/profile-missing.spec.ts` (new)

## Acceptance test to write first

- File: `tests/e2e/journeys/profile-missing.spec.ts`
- Test: `a job waiting for a capability raises a banner that leads to the instructions`
- Expected failure before the change: there are no system banners.

## Cases

- Page objects: `shell-page.ts`.
- Success: `ShellPage.banner('profile')` appears and links to Settings.
- Failure: The job is never re-sent without its capability.
- Recovery: When the double offers the profile the job runs and the banner clears.

## Acceptance criteria

- [x] The test above was seen to fail for that reason and now passes.
- [x] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [x] L2-051 AC2: Given the profile is not configured, when the job waits with `missing-capabilities`, then the requirement is kept and the owner sees how to configure it.
- [x] The screen matches the named mock states and passes the accessibility check in both themes.
- [x] `npm ci` and `npm test` pass (run where IPv6 is absent, so the two IPv6 cases of `StartFailureTests` could not run).
- [x] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

Adds the system banner host and `GET /api/status` that later banners extend with one status source each.

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
