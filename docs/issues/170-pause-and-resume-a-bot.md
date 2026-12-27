# 170 Pause and resume a bot

**Status:** Open

**Type:** Slice

**Journey:** Pause and resume a bot

**Effort:** 1

## Goal

A paused bot handles nothing, and resuming handles each kind of missed change once.

## Links

- Parent epic [043 — Pause and resume a bot](043-pause-and-resume-a-bot.md).
- Depends on [136](136-set-steps-daily-calls-and-approval-lifetime-for-a-bot.md), [148](148-keep-step-and-daily-limits-across-restarts.md).
- Requirements: [L2](../specs/L2.md) L2-001 AC3; L2-013 AC5.
- Design: [design: bots/manage-bots](../detailed-designs/bots/manage-bots/README.md), [design: wake-cycle/run-wake-ups](../detailed-designs/wake-cycle/run-wake-ups/README.md).
- Mocks: [bot-profile/paused](../mocks/pages/bot-profile/paused.html), [chat/paused](../mocks/pages/chat/paused.html), [notice bot-profile-toast/resumed](../mocks/notifications/bot-profile-toast/resumed.html).

## Files likely to change

- `src/TuttiBot.Application/Bots/BotService.cs`
- `src/TuttiBot.Host/Features/Bots/BotEndpoints.cs`
- `src/TuttiBot.Application/Wake/WakeUpHandler.cs`
- `src/TuttiBot.Application/Changes/CheckRunner.cs`
- `src/tutti-bot-web/projects/app/src/app/features/bot-profile/bot-profile-page/bot-profile-page.ts`
- `src/tutti-bot-web/projects/app/src/app/features/bot-profile/bot-profile-page/bot-profile-page.html`
- `src/tutti-bot-web/projects/app/src/app/features/bot-profile/bot-profile-page/bot-profile-page.scss`
- `src/tutti-bot-web/projects/app/src/app/features/bot-profile/bot-profile-api.ts`
- `tests/e2e/pages/bot-profile-page.ts`
- `tests/TuttiBot.Host.Tests/PauseTests.cs` (new)
- `tests/e2e/journeys/pause.spec.ts` (new)

## Acceptance test to write first

- File: `tests/TuttiBot.Host.Tests/PauseTests.cs`
- Test: `A_resumed_bot_handles_each_missed_change_once`
- Expected failure before the change: there is no pause route.

## Cases

- Page objects: `bot-profile-page.ts`.
- Success: `BotProfilePage.pause()` and `resume()`.
- Failure: While paused no job is sent.
- Recovery: A restart keeps it paused.

## Acceptance criteria

- [ ] The test above was seen to fail for that reason and now passes.
- [ ] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [ ] L2-001 AC3: Given a paused bot, when a timer, event or research time falls due, then no wake-up is handled; when the owner resumes it, then each kind of missed change is handled at most once.
- [ ] L2-013 AC5 (paused): Given a paused bot or a bot at its daily limit, when the owner sends a message, then it is saved and the chat states why no reply follows.
- [ ] The screen matches the named mock states and passes the accessibility check in both themes.
- [ ] `npm ci` and `npm test` pass.
- [ ] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
