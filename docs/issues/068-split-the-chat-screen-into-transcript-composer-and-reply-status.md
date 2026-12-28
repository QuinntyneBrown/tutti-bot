# 068 Split the chat screen into transcript, composer and reply status

**Status:** Completed

**Type:** Slice

**Journey:** Ask a bot for work

**Effort:** 0.5

## Goal

Sent messages show at once as saving, and later chat work edits its own component.

## Links

- Parent epic [001 — Ask a bot for work](001-ask-a-bot-for-work.md).
- Requirements: [L2](../specs/L2.md) L2-013 AC1, AC3, AC4, AC8; L2-069 AC3.
- Design: [design: chat/chat-with-a-bot](../detailed-designs/chat/chat-with-a-bot/README.md), [design: web/application-shell](../detailed-designs/web/application-shell/README.md), [design system: chat](../design-system/components/chat.html).
- Mocks: [chat/default](../mocks/pages/chat/default.html), [chat/sending](../mocks/pages/chat/sending.html), [chat/thinking](../mocks/pages/chat/thinking.html), [chat/empty](../mocks/pages/chat/empty.html), [chat/loading](../mocks/pages/chat/loading.html), [chat/error](../mocks/pages/chat/error.html).

## Files likely to change

- `src/tutti-bot-web/projects/app/src/app/features/chat/chat-page/chat-page.ts`
- `src/tutti-bot-web/projects/app/src/app/features/chat/chat-page/chat-page.html`
- `src/tutti-bot-web/projects/app/src/app/features/chat/chat-page/chat-page.scss`
- `src/tutti-bot-web/projects/app/src/app/features/chat/chat-transcript/chat-transcript.ts` (new)
- `src/tutti-bot-web/projects/app/src/app/features/chat/chat-transcript/chat-transcript.html` (new)
- `src/tutti-bot-web/projects/app/src/app/features/chat/chat-transcript/chat-transcript.scss` (new)
- `src/tutti-bot-web/projects/app/src/app/features/chat/chat-composer/chat-composer.ts` (new)
- `src/tutti-bot-web/projects/app/src/app/features/chat/chat-composer/chat-composer.html` (new)
- `src/tutti-bot-web/projects/app/src/app/features/chat/chat-composer/chat-composer.scss` (new)
- `src/tutti-bot-web/projects/app/src/app/features/chat/reply-status/reply-status.ts` (new)
- `src/tutti-bot-web/projects/app/src/app/features/chat/reply-status/reply-status.html` (new)
- `src/tutti-bot-web/projects/app/src/app/features/chat/reply-status/reply-status.scss` (new)
- `src/tutti-bot-web/projects/app/src/app/features/chat/chat-page/chat-page.spec.ts`
- `tests/e2e/pages/chat-page.ts`
- `tests/e2e/journeys/chat-send.spec.ts` (new)

## Acceptance test to write first

- File: `tests/e2e/journeys/chat-send.spec.ts`
- Test: `a sent message shows as saving within a second and its HTML stays text`
- Expected failure before the change: the message appears only after the host answers.

## Cases

- Page objects: `chat-page.ts`.
- Success: `ChatPage` sends, the message shows as saving, then saved, and the reply appears without a reload, at 360 to 1200 px.
- Failure: A message holding `<script>` is shown as text and nothing runs.
- Recovery: A failed send keeps the text in the composer and `ChatPage` sends it again once.

## Acceptance criteria

- [x] The test above was seen to fail for that reason and now passes.
- [x] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [x] L2-013 AC1: Given a bot, when the owner sends a message of 1 to 4,000 characters, then it is saved before it is acknowledged, shown in the chat within 1 s and creates a wake-up.
- [x] L2-013 AC3: Given the bot replies, when the reply is saved, then the open UI shows it without a reload.
- [x] L2-013 AC4: Given message text containing HTML or script, when it is shown, then it appears as text and nothing runs.
- [x] L2-069 AC3: Given a message is sent, when timed, then it shows as sent within 1 s.
- [x] L2-013 AC8 (Chat screen): The screens this item changes are usable at 360, 576, 768, 992 and 1200 px, with no sideways scroll or clipped control.
- [x] The screen matches the named mock states and passes the accessibility check in both themes.
- [x] `npm ci` and `npm test` pass (run where IPv6 is absent, so the two IPv6 cases of `StartFailureTests` could not run).
- [x] The change is UTF-8 text, tests included, with no binary file. It is 35 KiB: it was committed directly, so the 24 KiB limit for patches passed between jobs was not needed.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
