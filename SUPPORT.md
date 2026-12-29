# Getting help with Tutti Bot

Start with the [quick start](README.md#quick-start) and [setup guide](docs/setup.md).
For a suspected vulnerability, use the [security reporting instructions](SECURITY.md#report-a-vulnerability).

## Troubleshooting

| Symptom | What to check |
| --- | --- |
| The build fails | Compare `node --version` and `dotnet --version` with the [prerequisites](README.md#prerequisites). Run `npm ci` from the repository root. |
| The port is busy | Choose a [different port and data folder](docs/setup.md#data-folder-and-port). Use the same folder when opening the app. |
| The sign-in link expired | Leave `npm start` running. In a second terminal, run `npm run open` and use the new link within 60 seconds. |
| Messages are saved without replies | Check the Tutti connection in **Health** and the [thinking profile](docs/setup.md#configure-the-agent-profiles) in **Settings**. |
| Memory indexing is delayed | Run `npm run fetch:model` from the repository root, restart the foreground app and check **Health**. |
| Research is unavailable | Review the [research limits](docs/adr/0017-research-limits.md) before recording a containment check. |

## Report a bug or request a feature

Search the [issue index](docs/issues/README.md) or run `npm run issues`. If the problem is new,
[create a numbered issue file](CONTRIBUTING.md#find-or-file-work). Use the **Notes** section for
the operating system, relevant tool versions, steps to reproduce with synthetic data, expected
behavior and actual result. For a feature, describe the task you want to complete.

Remove credentials, sign-in links, personal messages and identifying information from any examples.
Keep database files and raw logs private.
