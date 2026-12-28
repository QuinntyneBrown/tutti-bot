# Tutti Bot

Personal bots that run on your own computer. Each bot is to have a purpose, goals and its own memory, to wake
when something changes, and to ask you before it does anything that can't be undone.
[Tutti](https://github.com/QuinntyneBrown/tutti) does their thinking, and Tutti Bot looks and behaves like
Tutti, using Tutti's design system.

![The Tutti Bot chat screen: a synthetic conversation with a bot called Scout about an example camera](docs/assets/screenshot-chat.png)

*The running app with synthetic data. The replies are scripted by the repository's Tutti test double; no AI
model wrote them.*

## Status

Tutti Bot is an early skeleton, **not yet usable as an assistant**. Run from a clean checkout, you can sign in,
create a bot and send it messages, which are saved. The bot does not reply, and the chat says "Tutti isn't set
up yet": there is no way yet to give the host Tutti's address and token. Replies work in the automated tests, against a test double.

| Feature | Status |
| --- | --- |
| Local web UI with sign-in, in light and dark themes | Built |
| Create a bot with a name and a purpose | Built |
| Chat in the web UI, kept across restarts | Built |
| A message wakes the bot, which thinks through a Tutti job | Built, reachable only from the tests |
| Connecting to your Tutti, and first-run setup | Planned |
| Secrets in the macOS Keychain and Windows Credential Manager (not yet run on Windows) | Built |
| Goals, memory and recall | Planned |
| Heartbeat, folder and job checks, scheduled research, watchlist | Planned |
| Actions policy, approvals and the action log | Planned |
| WhatsApp (the sidecar exists, but no message reaches a bot) | Planned |
| Email | Planned |
| Meetings and shared records | Planned |
| Installers for Windows and macOS that start Tutti Bot when you sign in, tested with stand-ins only | Works |

Screens for planned features say "Not built yet". [The journeys table](docs/journeys.md) lists what you will be
able to do; its percentages are worked out from [issues](docs/issues/README.md), and none are filed yet, so
every row reads 0%, including the parts built so far.

## Prerequisites

- [.NET SDK](https://dotnet.microsoft.com/download) 10.0.400 or a later .NET 10 SDK
- [Node.js](https://nodejs.org/) 22.22.3 or later 22, 24.15.0 or later 24, or 26 or later, with npm
- Git
- Python 3, for the contrast check in `npm test`
- PlantUML, optional: when installed, `npm test` also checks the diagrams

It has been run only on macOS. Windows is a target but is untested.

## Setup

```sh
git clone https://github.com/QuinntyneBrown/tutti-bot.git
cd tutti-bot
npm ci
```

`npm ci` also installs the web application's and the WhatsApp sidecar's packages, and points Git at the hooks
in `.githooks`. It needs an internet connection, as do the first .NET build and the first test run, which
download packages and a browser.

## Running

```sh
npm start
```

This builds the web application and the sidecar, then runs the host in the foreground on
<http://127.0.0.1:7420>. In a second terminal in the same folder, sign in with a link that works once, within
60 seconds:

```sh
npm run open
```

This opens your browser. To print the link without opening it, use `npm run open -- --print`. Stop the host
with Ctrl+C. Nothing is installed as a service.

Data is kept in `~/Library/Application Support/TuttiBot` on macOS and `%LOCALAPPDATA%\TuttiBot` on Windows. To
use another folder or port, for example to try it without touching your own data:

```sh
npm start -- --data /tmp/tutti-bot-try --port 7421
npm run open -- --data /tmp/tutti-bot-try
```

A bot remembers only with the embedding model on this computer: run `npm run fetch:model` once before `npm start`.

## Packaging

```sh
npm run fetch:model
npm run package -- osx-arm64
```

This builds a self-contained folder and archive, with digests, in `dist/packages`. Name no platform to build
`win-x64`, `win-arm64`, `osx-arm64` and `osx-x64`; add `--dry-run` to list the parts without building. On
a Mac, unpack the archive and run `installer/install.sh --dry-run`, then without `--dry-run`. On Windows, do the
same with `powershell -ExecutionPolicy Bypass -File installer\install.ps1 -DryRun`.

## Testing

```sh
npm test
```

This runs the script and document checks, the Angular and sidecar tests, the .NET tests and the Playwright
browser tests. They use test doubles, synthetic data, temporary folders and free ports, and reach no live
Tutti, WhatsApp or mail server, so two runs can share a computer.

To run only the browser tests:

```sh
npx playwright install chromium
npm run build:journeys
npx playwright test
```

## Connecting to Tutti

**Planned: you cannot connect yet.** The setup screen is not built.

The intended steps are:

1. In Tutti, open **Clients & network**, select **New client**, name it "Tutti Bot" and select
   **Create token**. Tutti shows the token once.
2. In Tutti, configure a custom agent profile named `tutti-bot-think` that can do nothing but write its output
   file ([ADR 0015](docs/adr/0015-untrusted-content-and-restricted-profiles.md),
   [ADR 0004](docs/adr/0004-thinking-through-tutti-jobs.md)). Research will need a second profile,
   `tutti-bot-research`.
3. In Tutti Bot's setup, enter Tutti's address and the token, and acknowledge what goes to your AI provider.
   The token is to be kept in the Keychain or Credential Manager, never in a file.

The part that talks to Tutti is built and tested against the test double:

- It uses only [Tutti's client API](https://github.com/QuinntyneBrown/tutti/tree/main/docs/client-api), with
  the token as a bearer token, over HTTPS (plain HTTP only to this computer). Certificate checks cannot be
  turned off.
- Each thinking step is a job: `POST /api/jobs` with an `Idempotency-Key`, `localOnly`, a 300-second limit, a
  JSON schema for the answer and the capability `agent:tutti-bot-think`. The host then reads the job until it
  ends.
- A client token sees and controls only the jobs it sent.

## Privacy

**What stays on your computer**

- The web UI and its API, which listen on loopback only and need a signed-in session.
- The database, `tutti-bot.db` in the data folder, with your bots and messages. It is **not encrypted**. On
  macOS the data folder is readable only by you; on Windows it relies on the permissions of your profile.
- Planned: memories and their vectors, made by an embedding model on this computer.

**What goes to the AI provider**

Bots think through agent CLIs that Tutti runs, so **every prompt goes to the AI provider of that CLI**. Today a
prompt holds the bot's name and purpose, your current message and up to 20 recent messages, within 24,000
characters. Planned features will add to it, **including recalled memories**. `localOnly` means the job runs on
this computer; it does not keep the prompt from the provider. Tutti also keeps the prompt and the answer in its
job history.

**Other services**

Planned WhatsApp messages will pass through WhatsApp, and planned email through your mail provider. Planned
research will read the web through the provider's agent.

## Other commands

| Command | Effect |
| --- | --- |
| `npm run build` | Builds the web application and the sidecar. |
| `npm run fetch:model` | Downloads the 90 MB embedding model into `models/` and checks its SHA-256. `npm run package` puts it in each package, `npm start` uses it, and `npm test` gets it when it is not there. |
| `npm run issues` | Browses the issues at <http://127.0.0.1:4321>. Set `PORT` to use another port. |
| `npm run test:performance` | Times a search of 10,000 synthetic vectors, for the planned memory search. |

## Repository layout

| Path | Purpose |
| --- | --- |
| `src/TuttiBot.Domain`, `.Application`, `.Infrastructure`, `.Host` | The .NET host |
| `src/tutti-bot-web` | The Angular application and the copy of `@tutti/components` |
| `src/whatsapp-sidecar` | Node and Baileys, behind the host |
| `tests/` | .NET tests, browser journeys in `e2e/`, fake sidecar and mail server in `fakes/` |
| `tools/tests/doubles/` | The Tutti test double and its scripted agent |
| `tools/journeys.mjs` | Keeps the journeys table in step with the issues |

## Documentation

- [Project brief](docs/project-brief.md): purpose, scope and success criteria
- [Architecture](docs/architecture.md), the authority where documents differ
- [Decision records](docs/adr/README.md), proposed by agents and not yet accepted by the owner
- Requirements: [L1](docs/specs/L1.md) and [L2](docs/specs/L2.md)
- [Detailed designs](docs/detailed-designs/README.md) and [estimates](docs/estimates/README.md)
- [Screen designs](docs/designs.md), [mocks](docs/mocks/README.md) and [design system](docs/design-system/README.md)

## Contributing

- Work is tracked as numbered Markdown files in [docs/issues](docs/issues/README.md), not GitHub Issues.
- Read [AGENTS.md](AGENTS.md) first. It holds the rules on the architecture, the design system, one type per
  file, and what tests must never touch.
- `npm test` must pass before a push.
- A Git hook updates the effort and completion columns of the journeys table on each commit. Don't edit them by
  hand or skip the hook.

## License

[MIT](LICENSE). The design system, component library and agent skills come from
[Tutti](https://github.com/QuinntyneBrown/tutti) under its MIT license.
