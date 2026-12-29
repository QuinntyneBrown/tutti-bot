<h1 align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="docs/assets/tutti-bot-dark.svg">
    <img src="docs/assets/tutti-bot-light.svg" alt="Tutti Bot" width="387">
  </picture>
</h1>

<p align="center">
  <a href="#quick-start">Quick start</a> ·
  <a href="docs/setup.md">Setup</a> ·
  <a href="docs/privacy.md">Privacy</a> ·
  <a href="CONTRIBUTING.md">Contributing</a> ·
  <a href="SUPPORT.md">Support</a>
</p>

Tutti Bot lets you run personal bots on Windows and macOS. Give each bot a purpose and goals, then chat
with it in a local web app. [Tutti](https://github.com/QuinntyneBrown/tutti) runs the AI agents that
answer messages and carry out tasks.

![Scout and a user discussing a camera in the Tutti Bot chat](docs/assets/screenshot-chat.png)

*The example uses synthetic data and scripted replies from the Tutti test double.*

> [!IMPORTANT]
> Tutti Bot is under development. The local database is unencrypted. When you connect Tutti, the agent's
> AI provider receives prompts that can include messages, goals and memories. Read the
> [privacy guide](docs/privacy.md) before entering personal information.

## What you can do

- **Manage bots.** Set instructions and goals, review and correct memories, or pause a bot.
- **Track work.** Schedule research, follow jobs, and check service status in Health.
- **Review actions.** Inspect approval requests, approve or decline them, and review the action log.
- **Work across bots.** Share records and bring bots together in meetings.

You can explore the interface without connecting Tutti. Replies require a
[configured agent profile](docs/setup.md#configure-the-agent-profiles). Research also requires a
[containment check](docs/setup.md#turn-on-research).

## Prerequisites

- [.NET SDK](https://dotnet.microsoft.com/download) 10.0.400 or a later .NET 10 SDK
- [Node.js](https://nodejs.org/) 22.22.3 or later 22.x, 24.15.0 or later 24.x, or 26 or later, with npm
- Git
- Windows or macOS
- An internet connection to download packages and the 90 MB embedding model
- For replies: [Tutti](https://github.com/QuinntyneBrown/tutti) and Claude Code or Codex CLI, signed in

## Quick start

```sh
git clone https://github.com/QuinntyneBrown/tutti-bot.git
cd tutti-bot
npm ci
npm run fetch:model
npm start
```

`npm start` builds the app and runs it in the foreground at <http://127.0.0.1:7420>. In a second terminal, in
the same folder, open a single-use sign-in link that expires after 60 seconds.

```sh
npm run open
```

The first sign-in opens setup, which connects Tutti Bot to Tutti and creates your first bot. To look around
without Tutti, go to <http://127.0.0.1:7420/bots> after you sign in. You can create bots and save messages, but
the bots don't reply.

To stop Tutti Bot, press Ctrl+C. `npm start` installs no service.

## Documentation

| Guide | What you'll find |
| --- | --- |
| [Setup](docs/setup.md) | Connect Tutti, configure memory and research, or install at sign-in |
| [Privacy](docs/privacy.md) and [security](SECURITY.md) | Data storage, external services, known limits and vulnerability reporting |
| [Support](SUPPORT.md) | Troubleshoot startup, sign-in and missing replies |
| [Development](docs/development.md) | Build commands, test suites and repository layout |
| [Architecture](docs/architecture.md) and [decision records](docs/adr/README.md) | The owner's architecture and proposed implementation decisions |
| [User journeys](docs/journeys.md) and [issues](docs/issues/README.md) | Progress calculated from the status of tracked work |

## Contributing

Read the [contributing guide](CONTRIBUTING.md) and [code of conduct](CODE_OF_CONDUCT.md).
We track work in [numbered Markdown files](docs/issues/README.md). Please keep vulnerability details
private and follow the [security reporting guide](SECURITY.md#report-a-vulnerability).

## License

Tutti Bot is released under the [MIT License](LICENSE). See [third-party notices](THIRD_PARTY_NOTICES.md)
for the design system, fonts, development tools and embedding model.
