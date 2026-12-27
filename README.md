# Tutti Bot

A personal assistant that runs on the owner's computer: bots that remember, watch for changes and ask before
they do anything that can't be undone. [Tutti](https://github.com/QuinntyneBrown/tutti) does their thinking.
It looks and behaves like Tutti, using Tutti's design system.

## What works today

This is the running skeleton that later work extends. The owner can sign in, create a bot and chat with it,
and a message wakes the bot through a Tutti job. Every other screen says "Not built yet".

Run from a clean checkout, the host cannot yet reach Tutti or WhatsApp: the Windows and macOS credential
stores that would hold their secrets are not built. Messages are saved and the chat says why no reply comes.
The tests answer them with test doubles.

## Getting started

### Prerequisites

- .NET SDK 10.0.400 or later
- Node.js 22 or later
- Git, and Python 3 for the contrast check
- PlantUML, optional: when installed, the design check also reads the diagrams

### Install and test

```sh
git clone https://github.com/QuinntyneBrown/tutti-bot.git
cd tutti-bot
npm ci
npm test
```

`npm ci` also installs the web application's and the sidecar's packages, and points Git at the tracked hooks
in `.githooks`. `npm test` runs the script and document checks, the Angular and sidecar tests, the .NET tests
and the Playwright journeys. It uses only free ports and temporary folders, so two copies can run at once. It
reaches no live Tutti, WhatsApp or mail server.

### Start

```sh
npm start
```

This builds the web application and the sidecar, then runs the host in the foreground on
`http://127.0.0.1:7420`. In a second terminal, sign in with a one-use link:

```sh
npm run open
```

Data is kept in `TuttiBot` under the computer's local application data folder. To try it without touching that
folder, pass another to both commands: `npm start -- --data <folder> --port <port>` and
`npm run open -- --data <folder>`. Stop the host with Ctrl+C. Nothing is installed as a service.

### Other commands

| Command | Effect |
| --- | --- |
| `npm run build` | Builds the web application and the sidecar. |
| `npm run build:journeys` | Builds what the browser journeys need, before `npx playwright test`. |
| `npm run fetch:model` | Downloads the embedding model into `models/` and checks its SHA-256. |
| `npm run issues` | Browses [the issues](docs/issues/README.md) at <http://127.0.0.1:4321>. |
| `npm run test:performance` | Times memory search over 10,000 vectors. |

## Repository layout

| Path | Purpose |
| --- | --- |
| `src/TuttiBot.Domain`, `.Application`, `.Infrastructure`, `.Host` | The .NET host |
| `src/tutti-bot-web` | The Angular application and the copy of `@tutti/components` |
| `src/whatsapp-sidecar` | Node and Baileys, behind the host |
| `tests/` | .NET tests, browser journeys in `e2e/`, fake sidecar and mail server in `fakes/` |
| `tools/tests/doubles/` | The Tutti test double and its scripted agent |
| `tools/journeys.mjs` | Keeps [the journeys table](docs/journeys.md) in step with the issues |

## Documentation

- [Architecture](docs/architecture.md) and [decision records](docs/adr/README.md)
- [Requirements](docs/specs/) and [detailed designs](docs/detailed-designs/README.md)
- [Screen designs](docs/designs.md), [mocks](docs/mocks/README.md) and [design system](docs/design-system/README.md)

## Contributing

Work is tracked as numbered files in [docs/issues](docs/issues/README.md). [AGENTS.md](AGENTS.md) holds the
rules, and `npm test` must pass.

## License

[MIT](LICENSE). The design system, component library and agent skills come from
[Tutti](https://github.com/QuinntyneBrown/tutti) under its MIT license.
