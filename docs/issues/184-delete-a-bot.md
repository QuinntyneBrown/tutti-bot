# 184 Delete a bot

**Status:** Open

**Type:** Slice

**Journey:** Delete a bot

**Effort:** 1

## Goal

Deleting a bot erases its private data, cancels its work and keeps shared records and a redacted log.

## Links

- Parent epic [055 — Delete a bot](055-delete-a-bot.md).
- Depends on [146](146-open-one-action-log-entry.md), [162](162-browse-edit-and-confirm-life-events.md), [170](170-pause-and-resume-a-bot.md).
- Requirements: [L2](../specs/L2.md) L2-001 AC4; L2-025 AC3; L2-040 AC5; L2-074 AC4.
- Design: [design: bots/manage-bots](../detailed-designs/bots/manage-bots/README.md), [design: platform/data-store](../detailed-designs/platform/data-store/README.md).
- Mocks: [dialog delete-bot/default](../mocks/dialogs/delete-bot/default.html), [dialog delete-bot/default-bot](../mocks/dialogs/delete-bot/default-bot.html), [dialog delete-bot/busy](../mocks/dialogs/delete-bot/busy.html), [dialog delete-bot/failed](../mocks/dialogs/delete-bot/failed.html), [notice bots-toast/deleted](../mocks/notifications/bots-toast/deleted.html).

## Files likely to change

- `src/TuttiBot.Application/Bots/BotDeletion.cs` (new)
- `src/TuttiBot.Infrastructure/Data/SqliteBotDeletion.cs` (new)
- `src/TuttiBot.Infrastructure/Data/SqliteBotDeletionModule.cs` (new)
- `src/TuttiBot.Host/Features/Bots/BotEndpoints.cs`
- `src/tutti-bot-web/projects/app/src/app/features/bot-profile/bot-profile-page/bot-profile-page.ts`
- `src/tutti-bot-web/projects/app/src/app/features/bot-profile/bot-profile-page/bot-profile-page.html`
- `src/tutti-bot-web/projects/app/src/app/features/bot-profile/bot-profile-page/bot-profile-page.scss`
- `src/tutti-bot-web/projects/app/src/app/features/bot-profile/delete-bot-dialog/delete-bot-dialog.ts` (new)
- `src/tutti-bot-web/projects/app/src/app/features/bot-profile/delete-bot-dialog/delete-bot-dialog.html` (new)
- `src/tutti-bot-web/projects/app/src/app/features/bot-profile/delete-bot-dialog/delete-bot-dialog.scss` (new)
- `src/tutti-bot-web/projects/app/src/app/features/bot-profile/bot-profile-api.ts`
- `tests/e2e/pages/bot-profile-page.ts`
- `tests/TuttiBot.Host.Tests/BotDeletionTests.cs` (new)
- `tests/e2e/journeys/delete-bot.spec.ts` (new)

## Acceptance test to write first

- File: `tests/TuttiBot.Host.Tests/BotDeletionTests.cs`
- Test: `Deleting_a_bot_leaves_no_private_row`
- Expected failure before the change: there is no delete route.

## Cases

- Page objects: `bot-profile-page.ts`.
- Success: `BotProfilePage.delete()` removes it; a schema check finds every private table has a bot ID.
- Failure: The default bot cannot be deleted.
- Recovery: A stop during deletion completes it at start.

## Acceptance criteria

- [ ] The test above was seen to fail for that reason and now passes.
- [ ] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [ ] L2-001 AC4: Given a bot, when the owner confirms its deletion, then its private data is erased, its unfinished jobs are cancelled, its open approvals are declined, and shared records and redacted action log entries remain.
- [ ] L2-040 AC5: Given a bot is deleted, when the log is read, then its entries keep kind, times, policy result and outcome, with content and reason redacted.
- [ ] L2-074 AC4: Given private data types, when the schema is checked, then each row carries its bot ID; shared types carry their writer.
- [ ] L2-025 AC3 (copies): Given three participants, when processing completes, then each has its own memories extracted from the whole transcript, and deleting one bot's copy leaves the others.
- [ ] The screen matches the named mock states and passes the accessibility check in both themes.
- [ ] `npm ci` and `npm test` pass.
- [ ] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
