# 080 Ask for progress with one button

**Status:** Completed

**Type:** Slice

**Journey:** Check how work is going

**Effort:** 0.5

## Goal

The chat has a progress button that gives the same answer.

## Links

- Parent epic [003 — Check how work is going](003-check-how-work-is-going.md).
- Depends on [079](079-answer-hows-it-going-from-saved-state.md).
- Requirements: [L2](../specs/L2.md) L2-014 AC4, AC5; L2-067 AC3.
- Design: [design: chat/chat-with-a-bot](../detailed-designs/chat/chat-with-a-bot/README.md).
- Mocks: [chat/how-is-it-going](../mocks/pages/chat/how-is-it-going.html), [chat/focus](../mocks/pages/chat/focus.html), [chat/slow](../mocks/pages/chat/slow.html).

## Files likely to change

- `src/tutti-bot-web/projects/app/src/app/features/chat/chat-composer/chat-composer.ts`
- `src/tutti-bot-web/projects/app/src/app/features/chat/chat-composer/chat-composer.html`
- `src/tutti-bot-web/projects/app/src/app/features/chat/chat-composer/chat-composer.scss`
- `src/tutti-bot-web/projects/app/src/app/features/chat/reply-status/reply-status.ts`
- `src/tutti-bot-web/projects/app/src/app/features/chat/reply-status/reply-status.html`
- `src/tutti-bot-web/projects/app/src/app/features/chat/reply-status/reply-status.scss`
- `src/tutti-bot-web/projects/app/src/app/features/chat/chat-api.ts`
- `tests/e2e/pages/chat-page.ts`
- `tests/e2e/journeys/progress.spec.ts` (new)

## Acceptance test to write first

- File: `tests/e2e/journeys/progress.spec.ts`
- Test: `the progress button lists jobs without a model call and announces the answer`
- Expected failure before the change: there is no button.

## Cases

- Page objects: `chat-page.ts`.
- Success: `ChatPage.progressButton` adds the answer, announced politely, at every width; a slow reply shows Tutti's reason.
- Failure: With the host down the button is disabled.
- Recovery: After reconnect the button works.

## Acceptance criteria

- [x] The test above was seen to fail for that reason and now passes.
- [x] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [x] L2-014 AC4 (button): Given the owner types "How's it going?" (any case, with or without punctuation or the apostrophe) or uses the progress button, when received, then the host answers with no model call.
- [x] L2-014 AC5: The screens this item changes are usable at 360, 576, 768, 992 and 1200 px, with no sideways scroll or clipped control.
- [x] L2-067 AC3 (replies): Given a new reply, approval request or failure, when it appears, then it is announced politely without moving focus.
- [x] The screen matches the named mock states and passes the accessibility check in both themes.
- [x] `npm ci` and `npm test` pass (run where IPv6 is absent, so the two IPv6 cases of `StartFailureTests` could not run).
- [x] The change is UTF-8 text, tests included, with no binary file. It is 49 KiB: it was committed directly, so the 24 KiB limit for patches passed between jobs was not needed.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
