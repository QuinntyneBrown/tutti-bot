# 090 Check and keep the Tutti token

**Status:** Open

**Type:** Slice

**Journey:** Connect to Tutti

**Effort:** 1

## Goal

The host checks the token and address and keeps the token only in the credential store.

## Links

- Parent epic [008 — Connect to Tutti](008-connect-to-tutti.md).
- Depends on [072](072-keep-secrets-in-the-macos-keychain.md), [084](084-follow-job-status-live.md).
- Requirements: [L2](../specs/L2.md) L2-027 AC1, AC3; L2-050 AC1.
- Design: [design: engine/send-jobs](../detailed-designs/engine/send-jobs/README.md), [design: security/sign-in-and-secrets](../detailed-designs/security/sign-in-and-secrets/README.md).
- Mocks: none named; this item adds no new screen state.

## Files likely to change

- `src/TuttiBot.Host/Features/Setup/EngineSettingsEndpoints.cs` (new)
- `src/TuttiBot.Application/Engine/EngineConnection.cs` (new)
- `src/TuttiBot.Infrastructure/Engine/TuttiEngineClient.cs`
- `tests/TuttiBot.Host.Tests/ConnectTests.cs` (new)

## Acceptance test to write first

- File: `tests/TuttiBot.Host.Tests/ConnectTests.cs`
- Test: `A_checked_token_is_stored_only_in_the_credential_store`
- Expected failure before the change: there is no settings route.

## Cases

- Page objects: none; checked at the code or host boundary.
- Success: The client name from `GET /api/client` is returned.
- Failure: A rejected token or untrusted certificate returns its reason; certificate checks stay on.
- Recovery: A second try after Tutti returns succeeds.

## Acceptance criteria

- [ ] The test above was seen to fail for that reason and now passes.
- [ ] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [ ] L2-027 AC1: Given setup, when the owner enters the token and Tutti address, then `GET /api/client` confirms it and the client's name is shown.
- [ ] L2-027 AC3: Given a certificate the computer does not trust, when the host connects, then it fails with that reason and never disables certificate checks.
- [ ] L2-050 AC1 (token): Given a configured product, when its files, database, logs, command lines and UI responses are searched for the synthetic secrets, then none is found.
- [ ] `npm ci` and `npm test` pass.
- [ ] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
