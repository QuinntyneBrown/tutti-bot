# 06 · Install on Windows

## Audience and outcome

For an owner setting up Tutti Bot on Windows. The film answers how to preview and install; tutti bot then starts at sign-in. It follows the approved script and shows the local setup, the expected result, and a check the owner can repeat.

## Scope and limitations

The local host and test UI use TuttiBot.TestHost with the repository's loopback Tutti double and synthetic records. No live Tutti service, real credential, email, or message appears. Installation evidence is a dry run; containment evidence is an explicitly synthetic fixture. The films contain no captions or subtitle track.

## Sources

- Issue: `docs/issues/247-windows-installer-upgrade-and-uninstall.md`
- Architecture: `docs/architecture.md#9-installation`
- Capture test: `tests/e2e/journeys/setup-model.spec.ts` — setup states what leaves the computer, then the first bot answers
- Code excerpt: `installer/windows/install.ps1` lines 57–59 (the task definition ties logon to this user)
- Approved record: `direction.json`; narration: `script.md`

## Visual assets

- Test captures: `windows-connected.png`, `windows-profiles.png`
- Other visuals: renderer-native flow, exchange, terminal, title, and end slides from the approved `slides.json`.

## Review

The project capture test passed with synthetic data. The rendered timing sheet and frames are in [run-sheet.md](run-sheet.md) and `frames/`. The approved plan is retained unchanged in `direction.json`.
