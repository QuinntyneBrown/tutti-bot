# 221 Check executable boundaries and solution layout

**Status:** Open

**Type:** Slice

**Journey:** Fix a failed start

**Effort:** 1

## Goal

Check executable boundaries and solution layout.

## Links

- Parent epic [230 Settings and engine capabilities](230-settings-and-engine-capabilities.md)
- [L2-073](../specs/L2.md#l2-073-solution-layout-and-processes) and [design](../detailed-designs/platform/data-store/README.md)

## Acceptance criteria

- [ ] L2-073 AC1 — Given the solution, when an architecture test runs, then Domain depends on no other project and Application does not depend on Infrastructure or Host.
- [ ] L2-073 AC4 — Given C# and TypeScript files, when checked, then each declares one type.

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
