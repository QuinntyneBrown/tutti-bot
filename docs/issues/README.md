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

## Filing work

Copy [the template](TEMPLATE.md) to a numbered Markdown file and link it below.
Start at 191 and never reuse a number. Keep one field per line. Use Open or
Completed for Status, Epic or Slice for Type, the exact journey name for Journey
and a numeric estimate in days for Effort. Only slices contribute to journey totals.
Record a blocker in Notes and leave the issue open until its criteria pass.

## Index

- [191 Concurrent retry](191-concurrent-retry.md)
- [192 Comparison fixture](192-comparison-fixture.md)
- [193 Platform fixtures](193-platform-fixtures.md)
