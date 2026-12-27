# 096 Record the containment check before any research

**Status:** Open

**Type:** Slice

**Journey:** Set up restricted agent profiles

**Effort:** 0.5

## Goal

Research stays off until the owner records that the hand check passed for a named CLI.

## Links

- Parent epic [009 — Set up restricted agent profiles](009-set-up-restricted-agent-profiles.md).
- Depends on [067](067-run-research-the-bot-proposes-as-a-restricted-tutti-job.md), [095](095-show-the-connection-and-profiles-on-settings.md).
- Requirements: [L2](../specs/L2.md) L2-051 AC3, AC4.
- Design: [design: actions/contain-untrusted-content](../detailed-designs/actions/contain-untrusted-content/README.md), [ADR 0017](../adr/0017-research-limits.md), [ADR 0023](../adr/0023-choices-the-delivery-plan-makes.md).
- Mocks: [dialog containment-check/default](../mocks/dialogs/containment-check/default.html), [dialog containment-check/invalid](../mocks/dialogs/containment-check/invalid.html), [dialog containment-check/busy](../mocks/dialogs/containment-check/busy.html), [dialog containment-check/failed](../mocks/dialogs/containment-check/failed.html), [settings/containment-passed](../mocks/pages/settings/containment-passed.html), [watchlist/research-off](../mocks/pages/watchlist/research-off.html), [limits/research-off](../mocks/pages/limits/research-off.html), [notice settings-toast/success](../mocks/notifications/settings-toast/success.html).

## Files likely to change

- `src/TuttiBot.Application/Research/ContainmentRecord.cs` (new)
- `src/TuttiBot.Application/Research/ResearchRunHandler.cs`
- `src/TuttiBot.Host/Features/Settings/ContainmentEndpoints.cs` (new)
- `src/tutti-bot-web/projects/app/src/app/features/settings/containment-dialog/containment-dialog.ts` (new)
- `src/tutti-bot-web/projects/app/src/app/features/settings/containment-dialog/containment-dialog.html` (new)
- `src/tutti-bot-web/projects/app/src/app/features/settings/containment-dialog/containment-dialog.scss` (new)
- `src/tutti-bot-web/projects/app/src/app/features/settings/profile-panel/profile-panel.ts`
- `src/tutti-bot-web/projects/app/src/app/features/settings/profile-panel/profile-panel.html`
- `src/tutti-bot-web/projects/app/src/app/features/settings/profile-panel/profile-panel.scss`
- `tests/e2e/pages/settings-page.ts`
- `tests/TuttiBot.Host.Tests/ContainmentTests.cs` (new)
- `tests/e2e/journeys/containment.spec.ts` (new)

## Acceptance test to write first

- File: `tests/TuttiBot.Host.Tests/ContainmentTests.cs`
- Test: `No_research_job_is_sent_until_the_check_is_recorded`
- Expected failure before the change: the only guard is a fixed refusal with no way to record.

## Cases

- Page objects: `settings-page.ts`.
- Success: `SettingsPage.recordContainmentCheck()` with a CLI and four ticks turns research on.
- Failure: Fewer than four ticks is refused; changing the Tutti address clears the record.
- Recovery: A restart keeps the record.

## Acceptance criteria

- [ ] The test above was seen to fail for that reason and now passes.
- [ ] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [ ] L2-051 AC3: Given the owner has not recorded that the containment check passed, when a research time arrives, then no research job is sent and the owner is told why.
- [ ] L2-051 AC4: Given the profile instructions, when the owner follows the check for a CLI by hand (a manual check, not automated), then it verifies that shell, other file access, connectors and tool servers fail and that the output file can be written.
- [ ] The screen matches the named mock states and passes the accessibility check in both themes.
- [ ] `npm ci` and `npm test` pass.
- [ ] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

The check itself is manual: the item adds the steps and `node tools/probe-research-limits.mjs` to the dialog's help.

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
