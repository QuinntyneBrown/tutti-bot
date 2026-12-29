# 01 · Ask a bot for work

> **Runtime:** about 85 seconds · **Audience:** Tutti Bot owners · **Prerequisites:** the local app

**Video:** [01-ask-a-bot-for-work.mp4](01-ask-a-bot-for-work.mp4) · **Slides:** [slides.html](slides.html) · **Audio:** [01-ask-a-bot-for-work.mp3](01-ask-a-bot-for-work.mp3) · **Transcript:** [script.md](script.md) · [Timed run sheet](run-sheet.md)

## Why this video exists
A chat request crosses the UI, host, durable storage and bot runner. This episode shows where the handoff happens and what the owner sees when it cannot proceed.

## Learning objectives
By the end, the viewer can:
- Create or choose a bot and send a concrete request using the chat controls.
- Explain when the message and wake-up are saved, and how the reply returns.
- Recover from a failed send or a paused bot without losing the conversation.

## Key questions
| Question | What a strong answer includes |
|---|---|
| When is a request accepted? | After message and wake-up are written together. |
| How does the reply appear? | The runner stores a reply and publishes a messages change. |
| What if the send fails? | The draft returns; reconnect and send again. |

## Code / assets on screen
| File | What to show |
|---|---|
| `src/tutti-bot-web/projects/app/src/app/features/bots/bots-page/bots-page.html` | New bot, Pause/Resume and Chat with Scout controls. |
| `src/tutti-bot-web/projects/app/src/app/features/chat/chat-composer/chat-composer.html` | Message to Scout and Send. |
| `src/tutti-bot-web/projects/app/src/app/features/chat/chat-page/chat-page.ts` | Optimistic send, failure draft restoration and reload after acceptance. |
| `src/TuttiBot.Host/Features/Chat/ChatEndpoints.cs` | POST `/api/bots/{botId}/messages`. |
| `src/TuttiBot.Application/Chat/ReceiveMessage.cs` | Message and wake-up handoff. |
| `src/TuttiBot.Infrastructure/Data/SqliteChatStore.cs` | Transactional message and wake-up insert. |
| `src/TuttiBot.Application/Wake/WakeQueue.cs` | Queue signal after persistence. |
| `tests/e2e/journeys/thread.spec.ts` | Synthetic scripted reply and persistence across restart. |
| `docs/detailed-designs/chat/chat-with-a-bot/diagrams/sequence-message.png` | Message sequence. |

## Run sheet
See [run-sheet.md](run-sheet.md) for the generated timed shots.

## Demo commands
Open the local app, choose **Bots**, then **New bot**. Create **Scout** with purpose **Compare a test camera price**. Choose **Chat with Scout**. Enter `Is the test camera cheaper?` in **Message to Scout**, then choose **Send**. These are synthetic details; the test journey uses the repository's Tutti double and a scripted reply.

## Pitfalls
The composer shows a saving state while Send is in flight. After a request error it restores the text and shows **Not sent**; if the host is offline, Send is disabled. The error recovery is covered with an HTTP 500 in `chat-page.spec.ts`. Paused bots retain the message but do not reply until resumed. The end-to-end journey proves persistence across a host restart with the Tutti double and a scripted reply. It does not measure latency against a live Tutti instance; Tutti job timing remains unmeasured.

## References
- `docs/architecture.md`, especially the component boundaries, chat storage and recovery sections.
- `docs/detailed-designs/chat/chat-with-a-bot/README.md` and `tests.md`.
- `docs/issues/237-add-pause-resume-bot-controls-and-verify-paused-chat-notice.md`.
- `tests/e2e/journeys/thread.spec.ts` and `tests/e2e/journeys/chat-held.spec.ts`.
