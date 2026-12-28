# 070 Say why no reply will follow

**Status:** Completed

**Type:** Slice

**Journey:** Ask a bot for work

**Effort:** 0.5

## Goal

A message to a paused bot or one at its limit is kept, and the chat says why it stays unanswered.

## Links

- Parent epic [001 — Ask a bot for work](001-ask-a-bot-for-work.md).
- Depends on [062](062-build-the-prompt-from-separate-sections-with-a-budget.md), [069](069-keep-a-long-chat-quick.md).
- Requirements: [L2](../specs/L2.md) L2-013 AC5, AC7.
- Design: [design: chat/chat-with-a-bot](../detailed-designs/chat/chat-with-a-bot/README.md).
- Mocks: [chat/paused](../mocks/pages/chat/paused.html), [chat/daily-limit](../mocks/pages/chat/daily-limit.html), [chat/step-limit](../mocks/pages/chat/step-limit.html), [chat/too-long](../mocks/pages/chat/too-long.html), [chat/invalid-answer](../mocks/pages/chat/invalid-answer.html).

## Files likely to change

- `src/TuttiBot.Host/Features/Chat/ReplyStatus.cs`
- `src/TuttiBot.Application/Chat/ReceiveMessage.cs`
- `src/TuttiBot.Application/Actions/MessageOwnerHandler.cs`
- `src/tutti-bot-web/projects/app/src/app/features/chat/reply-status/reply-status.ts`
- `src/tutti-bot-web/projects/app/src/app/features/chat/reply-status/reply-status.html`
- `src/tutti-bot-web/projects/app/src/app/features/chat/reply-status/reply-status.scss`
- `tests/TuttiBot.Host.Tests/HeldReplyTests.cs` (new)
- `tests/e2e/pages/chat-page.ts`
- `tests/e2e/journeys/chat-held.spec.ts` (new)

## Acceptance test to write first

- File: `tests/TuttiBot.Host.Tests/HeldReplyTests.cs`
- Test: `A_reply_from_a_wake_up_with_untrusted_text_keeps_the_mark`
- Expected failure before the change: the reply to an untrusted context is saved unmarked, or the paused reason is missing from the transcript.

## Cases

- Page objects: `chat-page.ts`.
- Success: `ChatPage` shows the paused, limit, step and too-long states with their mock wording.
- Failure: A bot at its limit saves the message and sends no job.
- Recovery: After midnight the held message is answered once and the line clears.

## Acceptance criteria

- [x] The test above was seen to fail for that reason and now passes.
- [x] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [x] L2-013 AC5: Given a paused bot or a bot at its daily limit, when the owner sends a message, then it is saved and the chat states why no reply follows.
- [x] L2-013 AC7: Given a reply made in a wake-up that held untrusted text, when saved, then it carries the untrusted mark for good.
- [x] The screen matches the named mock states and passes the accessibility check in both themes.
- [x] `npm ci` and `npm test` pass (run where IPv6 is absent, so the two IPv6 cases of `StartFailureTests` could not run).
- [x] The change is UTF-8 text, tests included, with no binary file. It is 28 KiB: it was committed directly, so the 24 KiB limit for patches passed between jobs was not needed.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
