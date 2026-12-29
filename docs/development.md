# Development

Read the [contributing guide](../CONTRIBUTING.md) first. Install the
[prerequisites](../README.md#prerequisites), then run `npm ci`.

## Commands

| Command | Effect |
| --- | --- |
| `npm ci` | Installs the root, web app and WhatsApp sidecar packages, and turns on the Git hooks in `.githooks`. |
| `npm run build` | Builds the web app and the sidecar. |
| `npm start` | Builds, then runs the host in the foreground. |
| `npm run open` | Opens a sign-in link for the running host. |
| `npm run fetch:model` | Downloads the embedding model into `models/` and checks its SHA-256. |
| `npm run package` | Builds release packages in `dist/packages`. Add `-- --dry-run` to list the parts. |
| `npm run issues` | Browses the issues at <http://127.0.0.1:4321>. Set `PORT` to use another port. |
| `npm run check:journeys` | Checks the journeys table and the issues. |
| `npm run test:performance` | Runs the [performance benchmarks](adr/0011-schedules-limits-and-performance.md) with synthetic data. |
| `npm test` | Runs all checks and tests. |

## Test

```sh
npm test
```

This runs the script and document checks, the Angular and sidecar tests, the .NET tests and the Playwright
browser tests. Before that, it installs Chromium for Playwright and gets the embedding model if needed. The
first run needs an internet connection.

`npm test` also needs Python 3, for the contrast check. PlantUML is optional: when it's installed, the diagram
sources are checked too.

**Known issue on Windows:** `npm run check:designs`, which `npm test` runs, reports that requirements differ
from `L2.md` when Git checks the files out with CRLF line endings (`core.autocrlf=true`). It passes on a
checkout with LF line endings.

To run only the browser tests:

```sh
npm run fetch:model
npx playwright install chromium
npm run build:journeys
npx playwright test
```

Tests use test doubles, synthetic data, temporary folders and free ports. They don't reach a live Tutti,
WhatsApp or mail server.

To run only the .NET tests:

```sh
npm run test:dotnet
```

## Repository layout

| Path | Purpose |
| --- | --- |
| `src/TuttiBot.Domain`, `.Application`, `.Infrastructure`, `.Host` | The .NET host |
| `src/tutti-bot-web` | The Angular app and the copy of `@tutti/components` |
| `src/whatsapp-sidecar` | Node and Baileys, behind the host |
| `installer/` | Windows and macOS installers |
| `scripts/` | Build, packaging and check scripts |
| `tests/` | .NET tests, browser journeys in `e2e/`, fake sidecar and mail server in `fakes/` |
| `tools/tests/doubles/` | The Tutti test double and its scripted agent |
| `tools/journeys.mjs` | Keeps the journeys table in step with the issues |

## Design references

Start with the [project brief](project-brief.md), [L1](specs/L1.md) and [L2](specs/L2.md) requirements,
and [detailed designs](detailed-designs/README.md). For UI changes, consult the
[screen designs](designs.md), [mocks](mocks/README.md) and [design system](design-system/README.md).
The [architecture](architecture.md) takes precedence.

## How Tutti Bot calls Tutti

- It uses only [Tutti's client API](https://github.com/QuinntyneBrown/tutti/tree/main/docs/client-api), with the
  token as a bearer token, over HTTPS. Plain HTTP works only to this computer.
- Each thinking step is a `POST /api/jobs` with an `Idempotency-Key`, `localOnly`, a 300-second limit, a JSON
  schema for the answer and the capability `agent:tutti-bot-think`.
- Research jobs require `agent:tutti-bot-research` and have a 30-minute limit.
- A client token sees and controls only the jobs it sent.
