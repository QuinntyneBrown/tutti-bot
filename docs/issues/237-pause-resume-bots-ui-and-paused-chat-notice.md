# 237 Add Pause/Resume bot controls and verify paused chat notice

**Status:** Completed

**Type:** Slice

**Journey:** Ask a bot for work

**Effort:** 0.5

## Goal

Let the owner pause and resume any bot directly from the Bots screen, and show a clear notice in the chat screen when messaging a paused bot.

## Links

- [L2-013](../specs/L2.md#l2-013-chats-and-messages)
- [L2-001](../specs/L2.md#l2-001-create-and-manage-bots)
- [manage-bots design](../detailed-designs/bots/manage-bots/README.md)

## Acceptance criteria

- [x] L2-001 AC3 — Given a bot on `/bots`, when the owner selects Pause, then the bot shows `Paused`; when the owner selects Resume, then it returns to `Active`.
- [x] L2-013 AC5 — Given a paused bot, when the owner sends a message in its chat, then the message is saved and the chat clearly states that the bot is paused and why no reply follows.
- [x] Both controls are accessible in light and dark themes via keyboard and pass `expectAccessible`.

## Definition of done

- [x] Check requirements and trace coverage.
- [x] Verify journey mapping.
- [x] Check affected Magic Patterns states — uses existing card footer button and inline status patterns.
- [x] Check HTML mocks in both themes — uses existing bots card and chat held state.
- [x] Verify component and token reuse — `@tutti/components` button and inline status tokens only.
- [x] Review detailed design.
- [x] Demonstrate a failing acceptance test, implement and run npm test.
- [x] Update requirements, issue and epic.

## Notes

`BotEndpoints` already exposes `POST /api/bots/{id}/pause` and `POST /api/bots/{id}/resume` with wake-up coalescing by origin, and `BotPauseResumeTests` already covers the backend API contract. Also added `BotsApi.remove()` for slice #238.

Verified: `scripts/check-app-styles.test.mjs` (3/3), `bots-page.spec.ts` (6/6), Angular production build, and Playwright E2E `bot-pause-resume.spec.ts` & `chat-held.spec.ts` (3/3, accessible in both themes).
