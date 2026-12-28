# 097 Edit a bot's name, purpose and agents file

**Status:** Completed

**Type:** Slice

**Journey:** Create or rename a bot

**Effort:** 1

## Goal

The bot profile edits a bot's name, purpose and agents file, applied from the next wake-up.

## Links

- Parent epic [010 — Create or rename a bot](010-create-or-rename-a-bot.md).
- Depends on [062](062-build-the-prompt-from-separate-sections-with-a-budget.md).
- Requirements: [L2](../specs/L2.md) L2-001 AC1, AC2, AC5; L2-002 AC1, AC3, AC4.
- Design: [design: bots/manage-bots](../detailed-designs/bots/manage-bots/README.md), [design system: form field](../design-system/components/form-field.html), [design system: list](../design-system/components/list.html).
- Mocks: [bot-profile/default](../mocks/pages/bot-profile/default.html), [bot-profile/loading](../mocks/pages/bot-profile/loading.html), [bot-profile/error](../mocks/pages/bot-profile/error.html), [bot-profile/saving](../mocks/pages/bot-profile/saving.html), [bot-profile/save-failed](../mocks/pages/bot-profile/save-failed.html), [bot-profile/invalid](../mocks/pages/bot-profile/invalid.html), [bot-profile/offline](../mocks/pages/bot-profile/offline.html), [bot-profile/focus](../mocks/pages/bot-profile/focus.html), [bot-profile/not-found](../mocks/pages/bot-profile/not-found.html), [bots/default](../mocks/pages/bots/default.html), [bots/loading](../mocks/pages/bots/loading.html), [bots/empty](../mocks/pages/bots/empty.html), [bots/error](../mocks/pages/bots/error.html), [bots/focus](../mocks/pages/bots/focus.html), [dialog new-bot/default](../mocks/dialogs/new-bot/default.html), [dialog new-bot/invalid](../mocks/dialogs/new-bot/invalid.html), [dialog new-bot/busy](../mocks/dialogs/new-bot/busy.html), [dialog new-bot/failed](../mocks/dialogs/new-bot/failed.html), [notice bot-profile-toast/success](../mocks/notifications/bot-profile-toast/success.html), [notice bots-toast/success](../mocks/notifications/bots-toast/success.html).

## Files likely to change

- `src/TuttiBot.Host/Features/Bots/BotEndpoints.cs`
- `src/TuttiBot.Application/Bots/BotService.cs` (new)
- `src/TuttiBot.Application/Bots/IBotStore.cs`
- `src/TuttiBot.Infrastructure/Data/SqliteBotStore.cs`
- `src/TuttiBot.Domain/Bots/Bot.cs`
- `src/TuttiBot.Application/Think/BotSection.cs`
- `src/tutti-bot-web/projects/app/src/app/features/bot-profile/bot-profile-page/bot-profile-page.ts`
- `src/tutti-bot-web/projects/app/src/app/features/bot-profile/bot-profile-page/bot-profile-page.html`
- `src/tutti-bot-web/projects/app/src/app/features/bot-profile/bot-profile-page/bot-profile-page.scss`
- `src/tutti-bot-web/projects/app/src/app/features/bot-profile/bot-form/bot-form.ts` (new)
- `src/tutti-bot-web/projects/app/src/app/features/bot-profile/bot-form/bot-form.html` (new)
- `src/tutti-bot-web/projects/app/src/app/features/bot-profile/bot-form/bot-form.scss` (new)
- `src/tutti-bot-web/projects/app/src/app/features/bot-profile/bot-profile-api.ts` (new)
- `tests/e2e/pages/bot-profile-page.ts` (new)
- `tests/TuttiBot.Host.Tests/BotEditTests.cs` (new)
- `tests/e2e/journeys/bot-edit.spec.ts` (new)

## Acceptance test to write first

- File: `tests/TuttiBot.Host.Tests/BotEditTests.cs`
- Test: `The_next_wake_up_uses_the_new_instructions_and_a_duplicate_name_is_refused`
- Expected failure before the change: there is no update route.

## Cases

- Page objects: `bot-profile-page.ts`.
- Success: `BotProfilePage.rename()` saves and the next prompt holds the new instructions.
- Failure: A blank, over-long or repeated name is refused with its reason and the values are kept.
- Recovery: A failed save keeps the form and Save works on retry.

## Acceptance criteria

- [x] The test above was seen to fail for that reason and now passes.
- [x] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [x] L2-001 AC1: Given no bot, when the owner creates one with a name of 1 to 60 characters and a purpose of 1 to 2,000 characters, then it is saved and listed, with the default policy and limits.
- [x] L2-001 AC2: Given an empty, over-long or already used name, when the owner saves, then the bot is not saved and the field states the fix.
- [x] L2-001 AC5: The screens this item changes are usable at 360, 576, 768, 992 and 1200 px, with no sideways scroll or clipped control.
- [x] L2-002 AC1: Given a bot, when the owner saves its agents file (up to 8,000 characters), then the next prompt for that bot contains the new text.
- [x] L2-002 AC3: Given two bots, when a prompt is built for one, then it holds nothing from the other's agents file or purpose.
- [x] L2-002 AC4: The screens this item changes are usable at 360, 576, 768, 992 and 1200 px, with no sideways scroll or clipped control.
- [x] The screen matches the named mock states and passes the accessibility check in both themes.
- [x] `npm ci` and `npm test` pass (run where IPv6 is absent, so the two IPv6 cases of `StartFailureTests` could not run).
- [x] The change is UTF-8 text, tests included, with no binary file. It is 51 KiB: it was committed directly, so the 24 KiB limit for patches passed between jobs was not needed.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
