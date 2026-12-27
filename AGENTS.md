# Tutti Bot

## Rules for this project

- docs/architecture.md is the owner's architecture and wins over other documents. Settle what it leaves open in docs/adr/ with reasons, marked as proposed by an agent. Do not contradict it silently.
- Tutti Bot uses Tutti's existing design system. Never invent a second brand, palette, type scale or component style.
- The Tutti source at ~/projects/tutti (same as https://github.com/QuinntyneBrown/tutti) is read-only: never edit, commit, build in or deploy it. Its client API reference is docs/client-api/.
- Never submit jobs to a live Tutti, use its database or tokens, or touch its service, certificates, hosts file or trust store. Test against the repository's Tutti test double.
- Never send real WhatsApp messages or email, sign up for anything or spend money. Tests use fakes, synthetic data, temporary databases and folders, and free ports, because several jobs run on this computer at once.
- Never install or start Tutti Bot as a service on this computer. Installers are tested with temporary folders and dry runs.
- One type per file in C# and TypeScript. Angular components: a folder each with separate .ts, .html and .scss files. BEM class names on the design tokens. No utility-class frameworks.
- docs/journeys.md holds one table and nothing else: Name | Description | Effort | Completion %.

## The journeys table and its Git hook

`npm ci` sets `core.hooksPath` to the tracked `.githooks` folder. Each commit then runs
`tools/journeys.mjs`, which rewrites the Effort and Completion % cells of `docs/journeys.md` from the issues
being committed and stages the file. It fails the commit on an unknown journey name, a description over 12
words or anything besides one table. So:

- Patches never contain `docs/journeys.md`, because the merge commit updates it. Change an issue's `Status`,
  `Effort` or `Journey` line and leave the table alone.
- Adding, renaming, reordering or describing a journey is an ordinary edit of the table, not of those cells.
- A commit that `git merge` or `git am` makes by itself gets the new table from the `post-merge` or
  `post-applypatch` hook. `git rebase` and
  `git cherry-pick` run no hook; run `node tools/journeys.mjs` and commit the result.
- Do not skip the hook with `--no-verify`.

## Issue tracking

Epics and issues are numbered Markdown files in docs/issues/, created from docs/issues/TEMPLATE.md and listed in docs/issues/README.md, which explains the fields. Browse them with `npm run issues`. Do not use GitHub Issues.
