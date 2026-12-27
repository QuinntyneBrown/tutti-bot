# 185 Handle an unavailable credential store

**Status:** Open

**Type:** Slice

**Journey:** Handle an unavailable credential store

**Effort:** 0.5

## Goal

The affected feature stops with a clear reason and nothing is written in plain text.

## Links

- Parent epic [056 — Handle an unavailable credential store](056-handle-an-unavailable-credential-store.md).
- Depends on [125](125-pause-proactive-work-when-the-agent-is-signed-out-or-at-its-limit.md), [179](179-replace-a-rejected-tutti-token.md).
- Requirements: [L2](../specs/L2.md) L2-050 AC3.
- Design: [design: security/sign-in-and-secrets](../detailed-designs/security/sign-in-and-secrets/README.md).
- Mocks: [settings/keychain-unavailable](../mocks/pages/settings/keychain-unavailable.html).

## Files likely to change

- `src/TuttiBot.Application/Status/SecretStoreStatusSource.cs` (new)
- `src/TuttiBot.Application/Engine/EngineConnection.cs`
- `src/TuttiBot.Application/Engine/EngineModule.cs`
- `src/tutti-bot-web/projects/app/src/app/features/settings/settings-page/settings-page.ts`
- `src/tutti-bot-web/projects/app/src/app/features/settings/settings-page/settings-page.html`
- `src/tutti-bot-web/projects/app/src/app/features/settings/settings-page/settings-page.scss`
- `src/tutti-bot-web/projects/app/src/app/features/setup/connect-step/connect-step.ts`
- `src/tutti-bot-web/projects/app/src/app/features/setup/connect-step/connect-step.html`
- `src/tutti-bot-web/projects/app/src/app/features/setup/connect-step/connect-step.scss`
- `tests/TuttiBot.Host.Tests/SecretStoreDownTests.cs` (new)
- `tests/e2e/journeys/credential-store.spec.ts` (new)

## Acceptance test to write first

- File: `tests/TuttiBot.Host.Tests/SecretStoreDownTests.cs`
- Test: `With_the_store_unavailable_nothing_is_written_to_disk`
- Expected failure before the change: setup shows a generic error.

## Cases

- Page objects: none; checked at the code or host boundary.
- Success: `SettingsPage` shows the reason.
- Failure: No file holds the synthetic token.
- Recovery: When the store returns, saving works.

## Acceptance criteria

- [ ] The test above was seen to fail for that reason and now passes.
- [ ] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [ ] L2-050 AC3: Given the credential store is unavailable, when a secret is needed, then the feature stops with a clear reason and nothing is written in plain text.
- [ ] The screen matches the named mock states and passes the accessibility check in both themes.
- [ ] `npm ci` and `npm test` pass.
- [ ] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
