# 202 Follow a live meeting and revisit its minutes

**Status:** Open

**Type:** Slice

**Journey:** Hold a meeting with bots

**Effort:** 2

## Goal

Follow a live meeting and revisit its minutes.

## Links

- Parent epic [226 Shared information and meetings](226-shared-information-and-meetings.md)
- [L2-025](../specs/L2.md#l2-025-meetings-and-minutes) and [design](../detailed-designs/records/meetings/README.md)

## Acceptance criteria

- [ ] L2-025 AC8 — Given the owner starts a meeting, when the start dialog is shown, then it warns that what a bot says can carry its memories to the other bots.
- [ ] L2-025 AC9 — Given viewport widths of 360 (XS), 576 (SM), 768 (MD), 992 (LG) and 1200 px (XL), when the owner uses the screens for this behaviour, then the page does not scroll sideways and every control is visible, unclipped and operable.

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
