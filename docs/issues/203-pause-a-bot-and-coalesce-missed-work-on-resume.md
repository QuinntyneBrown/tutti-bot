# 203 Pause a bot and coalesce missed work on resume

**Status:** Open

**Type:** Slice

**Journey:** Pause and resume a bot

**Effort:** 2

## Goal

Pause a bot and coalesce missed work on resume.

## Links

- Parent epic [227 Bot operation and diagnostics](227-bot-operation-and-diagnostics.md)
- [L2-001](../specs/L2.md#l2-001-create-and-manage-bots) and [design](../detailed-designs/bots/manage-bots/README.md)
- [L2-013](../specs/L2.md#l2-013-chats-and-messages) and [design](../detailed-designs/chat/chat-with-a-bot/README.md)

## Acceptance criteria

- [ ] L2-001 AC3 — Given a paused bot, when a timer, event or research time falls due, then no wake-up is handled; when the owner resumes it, then each kind of missed change is handled at most once.
- [ ] L2-013 AC5 — Given a paused bot or a bot at its daily limit, when the owner sends a message, then it is saved and the chat states why no reply follows.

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
