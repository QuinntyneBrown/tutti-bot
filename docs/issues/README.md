# Tutti Bot issues

Tutti Bot tracks its epics and issues as numbered Markdown files in this folder,
not as GitHub Issues. The Issues Viewer in `tools/issues-viewer/` lists them,
shows their status and completion, and opens the documents they link to.

## Browse

From the repository root, with Node.js 22 or later:

```sh
npm run issues
```

Then open <http://127.0.0.1:4321>. The viewer needs no `npm ci`, listens only on
this computer and updates when a file changes. Set `PORT` to use another port,
for example when Tutti's own viewer already holds 4321:

```sh
PORT=4322 npm run issues
```

Without a server, open `tools/issues-viewer/index.html` from disk and choose the
repository folder.

## Index

No issues yet. Add one line for each issue, in number order:
`- [001 Title](001-short-title.md)`.

## Write an issue

Copy [TEMPLATE.md](TEMPLATE.md) to `NNN-short-title.md`. Number from `001`
without gaps and never reuse a number.

| Line | Value |
| --- | --- |
| `# NNN Title` | The number and a short title |
| `**Status:**` | `Open` or `Completed` |
| `**Type:**` | `Slice`, `Epic`, `Bug` or `Operations` |
| `**Journey:**` | The exact journey name in `docs/journeys.md` |
| `**Effort:**` | A number of days |
| `- Parent epic …` | A link to the epic. Leave it out of an epic and of an issue with none. |
| `- Depends on …` | A link to each prerequisite. Leave it out when there is none. |

Each of these stays on a line of its own. Completion counts every issue except
epics. Checklist items (`- [ ]` and `- [x]`) are counted for each issue.

## Test the viewer

```sh
npm ci
npm test
```

The tests drive the viewer in Chromium over synthetic issues in temporary
folders, on free ports, and delete them afterwards. The first run downloads
Chromium.
