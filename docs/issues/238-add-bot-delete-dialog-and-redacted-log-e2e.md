# 238 Add bot deletion dialog and verify redacted action log

**Status:** Completed

**Type:** Slice

**Journey:** Review the action log

**Effort:** 0.5

## Goal

Let the owner delete a bot from its profile page with a confirmation dialog explaining what is erased and what remains, and verify end-to-end that shared records and redacted action log entries remain.

## Links

- [L2-001](../specs/L2.md#l2-001-create-and-manage-bots)
- [L2-040](../specs/L2.md#l2-040-action-log)
- [manage-bots design](../detailed-designs/bots/manage-bots/README.md)

## Acceptance criteria

- [x] L2-001 AC4 — Given a bot on `/bots/:botId/profile`, when the owner selects Delete bot and confirms, then its private data is erased, its unfinished jobs are cancelled, its open approvals are declined, and the owner returns to `/bots` with the bot removed.
- [x] L2-040 AC5 — Given a deleted bot had action log entries, when `/log` is opened, then those entries remain with `Redacted` content/reason while shared records stay intact.
- [x] The confirmation dialog is keyboard-accessible and passes `expectAccessible` in both themes.

## Definition of done

- [x] Check requirements and trace coverage.
- [x] Verify journey mapping.
- [x] Check affected Magic Patterns states — matches existing `dialog delete-bot` mock.
- [x] Check HTML mocks in both themes.
- [x] Verify component and token reuse — `@tutti/components` `<tutti-dialog>` and `<button tutti-button variant="danger">`.
- [x] Review detailed design.
- [x] Demonstrate a failing acceptance test, implement and run npm test.
- [x] Update requirements, issue and epic.

## Notes

`DELETE /api/bots/{id}` is already implemented by `SqliteBotEraser` and tested by `BotDeleteTests`. The new E2E test caught a real HTTP 500 bug: `SqliteBotEraser` wrote `'[redacted]'` into `action_log.content` instead of `NULL`, crashing `ActionTitle.Of` JSON parsing on `GET /api/log`. Fixed `SqliteBotEraser` to write `NULL` per the `ActionLogRow` contract and updated `BotDeleteTests`.

Verified: `BotDeleteTests` (1/1), `bot-delete.spec.ts` (1/1), `action-log.spec.ts` (2/2), `bot-edit.spec.ts` (2/2), style lint (3/3), Angular test suite, and `TuttiBot.Architecture.Tests` (39/39).
