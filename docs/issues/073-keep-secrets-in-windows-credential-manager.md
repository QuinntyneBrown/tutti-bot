# 073 Keep secrets in Windows Credential Manager

**Status:** Completed

**Type:** Slice

**Journey:** Ask a bot for work

**Effort:** 1

## Goal

On Windows secrets are stored in Credential Manager.

## Links

- Parent epic [001 — Ask a bot for work](001-ask-a-bot-for-work.md).
- Depends on [072](072-keep-secrets-in-the-macos-keychain.md).
- Requirements: [L2](../specs/L2.md) L2-050 AC1, AC3.
- Design: [design: security/sign-in-and-secrets](../detailed-designs/security/sign-in-and-secrets/README.md).
- Mocks: none named; this item adds no new screen state.

## Files likely to change

- `src/TuttiBot.Infrastructure/Secrets/CredentialManagerStore.cs` (new)
- `src/TuttiBot.Infrastructure/Secrets/ICredentialApi.cs` (new)
- `src/TuttiBot.Infrastructure/Secrets/NativeCredentialApi.cs` (new)
- `src/TuttiBot.Infrastructure/Secrets/SecretsModule.cs`
- `tests/TuttiBot.Infrastructure.Tests/CredentialManagerStoreTests.cs` (new)

## Acceptance test to write first

- File: `tests/TuttiBot.Infrastructure.Tests/CredentialManagerStoreTests.cs`
- Test: `A_secret_is_written_read_and_deleted_under_the_TuttiBot_name`
- Expected failure before the change: the store does not exist.

## Cases

- Page objects: none; checked at the code or host boundary.
- Success: Against a fake credential API the store writes `TuttiBot/tutti-token` and reads it back.
- Failure: An API error raises `SecretStoreUnavailable` and nothing is written to disk.
- Recovery: A later successful call works without a restart.

## Acceptance criteria

- [x] The test above was seen to fail for that reason and now passes.
- [x] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [x] L2-050 AC1 (Windows): Given a configured product, when its files, database, logs, command lines and UI responses are searched for the synthetic secrets, then none is found.
- [x] L2-050 AC3 (Windows): Given the credential store is unavailable, when a secret is needed, then the feature stops with a clear reason and nothing is written in plain text.
- [x] `npm ci` and `npm test` pass.
- [x] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

The native calls run only on Windows. Record that the owner has not yet run them there.

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
