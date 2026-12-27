# 095 Show the connection and profiles on Settings

**Status:** Open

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

- [ ] The test above was seen to fail for that reason and now passes.
- [ ] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [ ] L2-051 AC2 (instructions): Given the profile is not configured, when the job waits with `missing-capabilities`, then the requirement is kept and the owner sees how to configure it.
- [ ] L2-051 AC5 (Settings screen): The screens this item changes are usable at 360, 576, 768, 992 and 1200 px, with no sideways scroll or clipped control.
- [ ] The screen matches the named mock states and passes the accessibility check in both themes.
- [ ] `npm ci` and `npm test` pass.
- [ ] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
