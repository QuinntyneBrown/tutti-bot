# Contributing to Tutti Bot

Please follow the [code of conduct](CODE_OF_CONDUCT.md). For commands and tests, see
[Development](docs/development.md). For troubleshooting, see [Support](SUPPORT.md).

## Before you start

Read [AGENTS.md](AGENTS.md) and [the architecture](docs/architecture.md). The architecture takes precedence
over other documents. If it leaves a question open, record your choice and reasons in
[docs/adr](docs/adr/README.md), marked as proposed.

## Find or file work

Work is tracked as numbered Markdown files in [docs/issues](docs/issues/README.md). Don't use GitHub Issues.

- To browse issues, run `npm run issues`, then open <http://127.0.0.1:4321>.
- To add an issue, copy [the template](docs/issues/TEMPLATE.md) to the next number and add it to the index.
- Use an exact journey name from [the journeys table](docs/journeys.md).
- For a bug, include reproduction steps with synthetic data. For a feature, describe the outcome
  and how a reviewer can verify it.

## Make a change

1. Run `npm ci`. It installs packages and turns on the repository's Git hooks.
2. Make your change and add tests for it.
3. Update the issue's `Status`, `Effort` or `Journey` line if it changed.
4. Run `npm test`. It must pass before you push.

## Project rules

- Use Tutti's existing design system. Don't add a second brand, palette, type scale or component style.
- Put one type in each C# or TypeScript file.
- Give each Angular component its own folder, with separate `.ts`, `.html` and `.scss` files.
- Use BEM class names on the design tokens. Don't add a utility-class framework.
- Treat the Tutti source code as read-only.

## Keep tests safe

Tests use fakes, synthetic data, temporary databases and folders, and free ports, because several runs can share
a computer. Test against the repository's Tutti test double.

In development and tests, never:

- Submit jobs to a live Tutti, or use its database or tokens, or touch its service, certificates, hosts file or
  trust store.
- Send real WhatsApp messages or email, sign up for anything or spend money.
- Install or start Tutti Bot as a service. Test installers with temporary folders and dry runs.

## The journeys table

A Git hook calculates the **Effort** and **Completion %** columns of [docs/journeys.md](docs/journeys.md) from
the issues you commit, and stages the file.

- Don't edit those two columns by hand, and don't skip the hook with `--no-verify`.
- Don't include `docs/journeys.md` in patches. The merge commit updates it.
- You can edit the table to add, rename, reorder or describe a journey. Keep descriptions to 12 words.
- `git rebase` and `git cherry-pick` run no hook. Afterwards, run `node tools/journeys.mjs` and commit the
  result.

## Submit your change

Keep each change focused. Link the issue file, summarize the user-visible change and list the checks
you ran and their results. For interface changes, include a screenshot with synthetic data when useful.

For security problems, see [SECURITY.md](SECURITY.md). The repository is available under the
[MIT License](LICENSE).
