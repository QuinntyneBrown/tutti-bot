# Install on macOS

Audience: Tutti Bot owners who need to preview and install; tutti bot then starts at sign-in.

Question: Install on macOS

Outcome: Follow the synthetic example through the visible UI, implementation and a check the owner can perform.

Limitations: All browser states use synthetic data and the repository Tutti double. The macOS install is explained with display-only commands; this film does not claim that macOS installation or LaunchAgent behavior was executed here. The email approval is a fake executor and is never delivered.

Objectives:

- Show the exact directed UI action and resulting state.
- Trace the behavior to the cited source lines.
- End with the directed owner check.

Source excerpt: `installer/macos/install.sh:12–14` (Per-user LaunchAgent label, program and data paths. The upgrade replaces program files separately.)

Sources:

- `docs/issues/248-macos-installer-upgrade-and-uninstall.md`
- `docs/architecture.md#9-installation`
- `tests/e2e/journeys/shell.spec.ts`
- `tests/TuttiBot.Host.Tests/InstallFileTests.cs`
- `scripts/install-macos.test.mjs`
- `installer/macos/install.sh`

Capture assets: `mac-bots.png`, `mac-services.png`. Captured by the project journey tests at 1920×1080 CSS pixels with device scale 1.5. All captured states contain synthetic test data.

Visual system: Existing Tutti Night, Paper and Signal tokens, Inter and JetBrains Mono from the project design system; existing film renderer and supplied Port of Spain music.

[Run sheet](run-sheet.md)
