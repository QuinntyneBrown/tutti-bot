# Ask a bot for work

Audience: Tutti Bot owners who need to send a message; the bot replies and starts tutti jobs.

Question: Ask a bot for work

Outcome: Follow the synthetic example through the visible UI, implementation and a check the owner can perform.

Limitations: All browser states use synthetic data and the repository Tutti double. The macOS install is explained with display-only commands; this film does not claim that macOS installation or LaunchAgent behavior was executed here. The email approval is a fake executor and is never delivered.

Objectives:

- Show the exact directed UI action and resulting state.
- Trace the behavior to the cited source lines.
- End with the directed owner check.

Source excerpt: `src/TuttiBot.Application/Chat/ReceiveMessage.cs:44–46` (Handle, downstream of the messages endpoint, after the chat store accepts the message.)

Sources:

- `docs/issues/237-pause-resume-bots-ui-and-paused-chat-notice.md`
- `docs/architecture.md#2-inside-the-host`
- `docs/architecture.md#3-the-wake-cycle`
- `tests/e2e/journeys/thread.spec.ts`
- `tests/e2e/journeys/chat-send.spec.ts`
- `tests/TuttiBot.Host.Tests/ThreadTests.cs`
- `src/TuttiBot.Host/Features/Chat/ChatEndpoints.cs`

Capture assets: `camera-draft.png`, `camera-reply.png`. Captured by the project journey tests at 1920×1080 CSS pixels with device scale 1.5. All captured states contain synthetic test data.

Visual system: Existing Tutti Night, Paper and Signal tokens, Inter and JetBrains Mono from the project design system; existing film renderer and supplied Port of Spain music.

[Run sheet](run-sheet.md)
