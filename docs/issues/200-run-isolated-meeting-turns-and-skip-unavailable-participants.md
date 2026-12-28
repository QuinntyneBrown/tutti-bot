# 200 Run isolated meeting turns and skip unavailable participants

**Status:** Open

**Type:** Slice

**Journey:** Hold a meeting with bots

**Effort:** 2

## Goal

Run isolated meeting turns and skip unavailable participants.

## Links

- Parent epic [226 Shared information and meetings](226-shared-information-and-meetings.md)
- [L2-025](../specs/L2.md#l2-025-meetings-and-minutes) and [design](../detailed-designs/records/meetings/README.md)

## Acceptance criteria

- [ ] L2-025 AC1 — Given the owner starts a meeting with two bots, when a message is sent, then the bots answer one at a time, and each turn uses only that bot's private data and the transcript.
- [ ] L2-025 AC4 — Given a bot reaches a limit during a meeting, when its turn comes, then it is skipped with a visible reason.
- [ ] L2-025 AC7 — Given any bot, when it reads minutes, then all minutes are available to it.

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
