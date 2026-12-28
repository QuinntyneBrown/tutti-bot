# 208 Gate arbitrary jobs on the exact approved prompt

**Status:** Open

**Type:** Slice

**Journey:** Approve a general job

**Effort:** 2

## Goal

Gate arbitrary jobs on the exact approved prompt.

## Links

- Parent epic [228 Controlled actions](228-controlled-actions.md)
- [L2-028](../specs/L2.md#l2-028-create-jobs) and [design](../detailed-designs/engine/send-jobs/README.md)
- [L2-052](../specs/L2.md#l2-052-untrusted-content-causes-no-outside-action) and [design](../detailed-designs/actions/contain-untrusted-content/README.md)

## Acceptance criteria

- [ ] L2-028 AC3 — Given a job whose content can include personal information, when sent, then `localOnly` is true; the host defaults to true.
- [ ] L2-052 AC6 — Given a job on an unrestricted profile whose content came from untrusted text, when proposed, then it asks.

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
