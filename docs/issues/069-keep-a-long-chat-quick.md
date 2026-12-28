# 069 Keep a long chat quick

**Status:** Completed

**Type:** Slice

**Journey:** Ask a bot for work

**Effort:** 0.5

## Goal

A chat of 10,000 messages opens its newest 50 and typing stays responsive.

## Links

- Parent epic [001 — Ask a bot for work](001-ask-a-bot-for-work.md).
- Depends on [068](068-split-the-chat-screen-into-transcript-composer-and-reply-status.md).
- Requirements: [L2](../specs/L2.md) L2-069 AC1, AC2, AC4.
- Design: [design: chat/chat-with-a-bot](../detailed-designs/chat/chat-with-a-bot/README.md), [design: web/application-shell](../detailed-designs/web/application-shell/README.md).
- Mocks: [chat/default](../mocks/pages/chat/default.html), [chat/loading](../mocks/pages/chat/loading.html).

## Files likely to change

- `src/tutti-bot-web/projects/app/src/app/features/chat/chat-transcript/chat-transcript.ts`
- `src/tutti-bot-web/projects/app/src/app/features/chat/chat-transcript/chat-transcript.html`
- `src/tutti-bot-web/projects/app/src/app/features/chat/chat-transcript/chat-transcript.scss`
- `tests/TuttiBot.Host.Tests/TranscriptPagingTests.cs` (new)
- `tests/TuttiBot.Testing/ChatSeeder.cs` (new)
- `tests/e2e/journeys/chat-large.spec.ts` (new)
- `tests/e2e/pages/chat-page.ts`

## Acceptance test to write first

- File: `tests/e2e/journeys/chat-large.spec.ts`
- Test: `a chat of 10,000 messages is usable in two seconds and loads 50`
- Expected failure before the change: the transcript has no earlier-page scroll handling and the timing is not asserted.

## Cases

- Page objects: `chat-page.ts`.
- Success: `ChatPage` shows 50 messages within 2 s of opening and typing appears within 100 ms.
- Failure: A failed earlier page keeps the shown messages and offers Try again.
- Recovery: Try again loads the page once, with no duplicate message.

## Acceptance criteria

- [x] The test above was seen to fail for that reason and now passes.
- [x] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [x] L2-069 AC1: Given a warm host, when the UI is opened, then its first screen is usable within 2 s.
- [x] L2-069 AC2: Given a chat of 10,000 messages, when opened, then only a page of at most 50 loads first and typing shows within 100 ms.
- [x] L2-069 AC4 (Chat screen): The screens this item changes are usable at 360, 576, 768, 992 and 1200 px, with no sideways scroll or clipped control.
- [x] The screen matches the named mock states and passes the accessibility check in both themes.
- [x] `npm ci` and `npm test` pass (run where IPv6 is absent, so the two IPv6 cases of `StartFailureTests` could not run).
- [x] The change is UTF-8 text, tests included, with no binary file. It is 25 KiB: it was committed directly, so the 24 KiB limit for patches passed between jobs was not needed.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
