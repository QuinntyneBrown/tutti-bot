# 220 Verify containment and minimal research prompts for all job purposes

**Status:** Open

**Type:** Slice

**Journey:** Set up restricted agent profiles

**Effort:** 2

## Goal

Verify containment and minimal research prompts for all job purposes.

## Links

- Parent epic [230 Settings and engine capabilities](230-settings-and-engine-capabilities.md)
- [L2-051](../specs/L2.md#l2-051-restricted-profiles-for-models-that-read-untrusted-text) and [design](../detailed-designs/actions/contain-untrusted-content/README.md)
- [L2-052](../specs/L2.md#l2-052-untrusted-content-causes-no-outside-action) and [design](../detailed-designs/actions/contain-untrusted-content/README.md)

## Acceptance criteria

- [ ] L2-051 AC1 — Given any such job, when sent, then `requiredCapabilities` holds the matching `agent:` capability.
- [ ] L2-051 AC3 — Given the owner has not recorded that the containment check passed, when a research time arrives, then no research job is sent and the owner is told why.
- [ ] L2-052 AC4 — Given a research job prompt, when inspected, then it holds only the question and needed watchlist fields, with no memory, contact, chat or secret.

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
