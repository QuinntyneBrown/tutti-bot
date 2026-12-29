# Security

## Report a vulnerability

If GitHub shows **Report a vulnerability** on the repository's
[Security page](https://github.com/QuinntyneBrown/tutti-bot/security), use it to submit a private report.
If the option is unavailable, ask the maintainer for a private channel before sharing details.
The project has no published security mailbox, supported release list or response schedule.

Include the affected commit, operating system, expected behavior, observed impact and steps to reproduce
with synthetic data. Keep vulnerability details out of public issue files, commits and pull requests.
Never include real credentials, sign-in links, personal data or database files.

## Protections

- The web app and its API listen on loopback only and need a signed-in session.
- The Tutti token and other secrets are kept in Windows Credential Manager or macOS Keychain.
- Tutti Bot keeps its stored secrets out of prompts.
- Models that read outside text run only under
  [restricted Tutti profiles](docs/setup.md#configure-the-agent-profiles).
- Research stays off until you record that you checked its containment.
- An outside action that follows from web or file text asks for your approval.

## Known limits

- The database isn't encrypted.
- Tutti Bot can't verify what an agent profile enforces. The limits are the agent CLI's own checks, not an
  operating-system boundary.
- Research can send text from its prompt to any server, in a search query or a web address.
- Claude Code's web reader can open `https://127.0.0.1` addresses.
- Codex CLI still loads your `~/.codex/AGENTS.md`. Keep nothing private in it.
- Don't use `agy` for a restricted profile. It didn't hold the limits.
- The CLI containment tests didn't cover Windows.
- Some hardening work is [still open](docs/journeys.md) under "Withstand hostile content".

For the test method and results, see [ADR 0017](docs/adr/0017-research-limits.md). For data handling, see
[Privacy](docs/privacy.md).
