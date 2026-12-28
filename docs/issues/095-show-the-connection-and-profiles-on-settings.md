# 095 Show the connection and profiles on Settings

**Status:** Completed

**Type:** Slice

**Journey:** Set up restricted agent profiles

**Effort:** 0.5

## Goal

Settings shows the Tutti connection, both profiles and how to configure them.

## Links

- Parent epic [009 — Set up restricted agent profiles](009-set-up-restricted-agent-profiles.md).
- Depends on [094](094-keep-jobs-waiting-for-a-missing-profile-and-say-how-to-add-it.md).
- Requirements: [L2](../specs/L2.md) L2-051 AC2, AC5.
- Design: [design: actions/contain-untrusted-content](../detailed-designs/actions/contain-untrusted-content/README.md), [design system: settings section](../design-system/components/settings-section.html), [design system: code block](../design-system/components/code-block.html).
- Mocks: [settings/default](../mocks/pages/settings/default.html), [settings/loading](../mocks/pages/settings/loading.html), [settings/error](../mocks/pages/settings/error.html), [settings/profile-missing](../mocks/pages/settings/profile-missing.html), [settings/focus](../mocks/pages/settings/focus.html), [settings/offline](../mocks/pages/settings/offline.html).

## Files likely to change

- `src/tutti-bot-web/projects/app/src/app/features/settings/settings-page/settings-page.ts`
- `src/tutti-bot-web/projects/app/src/app/features/settings/settings-page/settings-page.html`
- `src/tutti-bot-web/projects/app/src/app/features/settings/settings-page/settings-page.scss`
- `src/tutti-bot-web/projects/app/src/app/features/settings/profile-panel/profile-panel.ts` (new)
- `src/tutti-bot-web/projects/app/src/app/features/settings/profile-panel/profile-panel.html` (new)
- `src/tutti-bot-web/projects/app/src/app/features/settings/profile-panel/profile-panel.scss` (new)
- `src/tutti-bot-web/projects/app/src/app/features/settings/settings-api.ts` (new)
- `src/TuttiBot.Host/Features/Settings/SettingsEndpoints.cs` (new)
- `tests/e2e/pages/settings-page.ts` (new)
- `tests/e2e/journeys/settings-profiles.spec.ts` (new)

## Acceptance test to write first

- File: `tests/e2e/journeys/settings-profiles.spec.ts`
- Test: `settings lists both profiles with their instructions at every width`
- Expected failure before the change: the screen says "Not built yet".

## Cases

- Page objects: `settings-page.ts`.
- Success: `SettingsPage` shows client name, both profiles, their state and the arguments to use.
- Failure: A failed load shows the error pattern.
- Recovery: Try again recovers.

## Acceptance criteria

- [x] The test above was seen to fail for that reason and now passes.
- [x] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [x] L2-051 AC2 (instructions): Given the profile is not configured, when the job waits with `missing-capabilities`, then the requirement is kept and the owner sees how to configure it.
- [x] L2-051 AC5 (Settings screen): The screens this item changes are usable at 360, 576, 768, 992 and 1200 px, with no sideways scroll or clipped control.
- [x] The screen matches the named mock states and passes the accessibility check in both themes.
- [x] `npm ci` and `npm test` pass (run where IPv6 is absent, so the two IPv6 cases of `StartFailureTests` could not run).
- [x] The change is UTF-8 text, tests included, with no binary file. It is 34 KiB: it was committed directly, so the 24 KiB limit for patches passed between jobs was not needed.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
