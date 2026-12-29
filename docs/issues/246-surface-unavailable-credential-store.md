# 246 Surface unavailable credential store failures without plaintext leaks

**Status:** Completed

**Type:** Slice

**Journey:** Handle an unavailable credential store

**Effort:** 0.25

## Goal

Surface an unavailable OS credential store clearly via `/api/status` and verify that affected features refuse with a clear reason while storing zero secrets in plaintext.

## Links

- [L2-050](../specs/L2.md#l2-050-secrets-in-the-credential-store)
- [sign-in-and-secrets design](../detailed-designs/security/sign-in-and-secrets/README.md)

## Acceptance criteria

- [x] L2-050 AC1 — Given a configured product, when files, database, and UI responses are inspected, then no synthetic secret appears in plaintext.
- [x] L2-050 AC3 — Given the credential store is unavailable, when Tutti token or email settings are saved, then the host returns `503` with a clear reason, `/api/status` reports the credential store failure, and zero secrets are written to disk or the database.

## Definition of done

- [x] Check requirements and trace coverage.
- [x] Verify journey mapping.
- [x] Check affected Magic Patterns states — N/A: uses existing shell warning banner.
- [x] Check HTML mocks in both themes — N/A: no new UI component.
- [x] Verify component and token reuse — N/A: no new UI component.
- [x] Review detailed design.
- [x] Demonstrate a failing acceptance test, implement and run npm test.
- [x] Update requirements, issue and epic.

## Notes

- Added `SecretStoreStatusSource` in `src/TuttiBot.Application/Status/SecretStoreStatusSource.cs`, registered in `StatusModule.cs`.
- Verified `CredentialStoreUnavailableTests` (1/1 passed), `TuttiBot.Architecture.Tests` (39/39 passed), and `CredentialManagerStoreTests|KeychainStoreTests` (10/10 passed).
- Live Windows Credential Manager calls remain outside automated test scope per `AGENTS.md`.
