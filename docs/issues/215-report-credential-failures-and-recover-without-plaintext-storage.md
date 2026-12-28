# 215 Report credential failures and recover without plaintext storage

**Status:** Open

**Type:** Slice

**Journey:** Handle an unavailable credential store

**Effort:** 1

## Goal

Report credential failures and recover without plaintext storage.

## Links

- Parent epic [229 Recovery and lifecycle](229-recovery-and-lifecycle.md)
- [L2-050](../specs/L2.md#l2-050-secrets-in-the-credential-store) and [design](../detailed-designs/security/sign-in-and-secrets/README.md)

## Acceptance criteria

- [ ] L2-050 AC1 — Given a configured product, when its files, database, logs, command lines and UI responses are searched for the synthetic secrets, then none is found.
- [ ] L2-050 AC2 — Given the WhatsApp sign-in state on disk, when read without the key in the credential store, then it cannot be used.
- [ ] L2-050 AC3 — Given the credential store is unavailable, when a secret is needed, then the feature stops with a clear reason and nothing is written in plain text.

## Definition of done

- [ ] Check requirements and trace coverage.
- [ ] Verify journey mapping.
- [ ] Check affected Magic Patterns states.
- [ ] Check HTML mocks in both themes.
- [ ] Verify component and token reuse.
- [ ] Review detailed design.
- [ ] Demonstrate a failing acceptance test, implement and run npm test.
- [ ] Update requirements, issue and epic.

## Notes

Use isolated doubles and synthetic data. Document any inapplicable steps here.
