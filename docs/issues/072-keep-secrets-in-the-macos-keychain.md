# 072 Keep secrets in the macOS Keychain

**Status:** Completed

**Type:** Slice

**Journey:** Ask a bot for work

**Effort:** 1

## Goal

On macOS the Tutti token and other secrets are stored in the Keychain, so the installed host can reach Tutti.

## Links

- Parent epic [001 — Ask a bot for work](001-ask-a-bot-for-work.md).
- Requirements: [L2](../specs/L2.md) L2-050 AC1, AC3.
- Design: [design: security/sign-in-and-secrets](../detailed-designs/security/sign-in-and-secrets/README.md).
- Mocks: none named; this item adds no new screen state.

## Files likely to change

- `src/TuttiBot.Infrastructure/Secrets/KeychainStore.cs` (new)
- `src/TuttiBot.Infrastructure/Secrets/KeychainApi.cs` (new)
- `src/TuttiBot.Infrastructure/Secrets/SecretsModule.cs` (new)
- `tests/TuttiBot.Infrastructure.Tests/KeychainStoreTests.cs` (new)

## Acceptance test to write first

- File: `tests/TuttiBot.Infrastructure.Tests/KeychainStoreTests.cs`
- Test: `A_secret_round_trips_through_a_temporary_keychain_and_reaches_no_file`
- Expected failure before the change: only the refusing store exists.

## Cases

- Page objects: none; checked at the code or host boundary.
- Success: A synthetic secret is set, read and deleted in a keychain file made in a temporary folder.
- Failure: A locked or missing keychain raises `SecretStoreUnavailable` with a reason and writes nothing in plain text.
- Recovery: After the keychain is unlocked again, the next read succeeds without a restart.

## Acceptance criteria

- [x] The test above was seen to fail for that reason and now passes.
- [x] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [x] L2-050 AC1: Given a configured product, when its files, database, logs, command lines and UI responses are searched for the synthetic secrets, then none is found.
- [x] L2-050 AC3: Given the credential store is unavailable, when a secret is needed, then the feature stops with a clear reason and nothing is written in plain text.
- [x] `npm ci` and `npm test` pass.
- [x] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

The test never opens the login keychain. On other systems it asserts that the store is not registered.

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
