# Install on Windows and macOS and start at sign-in

## Overview

Tutti runs inside the owner's signed-in session so that the agent CLIs keep their sign-ins. Tutti Bot starts
the same way, so that it can reach Tutti and the owner's credential store
([ADR 0001](../../../adr/0001-start-in-the-signed-in-session.md)).

**release package** — archive for one operating system and processor, holding the self-contained host, the
built UI, the sidecar with its packages, the embedding model and the installer

**dry run** — installer mode that lists each change and makes none

The test scenarios for every acceptance criterion are in [tests.md](tests.md).

## Description

**Package.** `npm run package` (`scripts/package.mjs`) builds `dist/packages/tutti-bot-<platform>` for
`win-x64`, `win-arm64`, `osx-arm64` and `osx-x64`, or for the platforms named. It publishes the host
self-contained, builds the UI into `wwwroot/`, puts the sidecar and its locked production packages in
`sidecar/`, where the host looks for both, and adds `model/model.onnx` and `model/vocab.txt` after it checks the
digests of [ADR 0020](../../../adr/0020-embedding-model.md). `npm run fetch:model` gets those two files; a
missing or changed one stops the run by name before anything is built. `installer/<windows or macos>/` is copied
to `installer/` once it exists. `manifest.json` lists each other file with its SHA-256. The folder is also
archived as `tutti-bot-<platform>.tar.gz`, with its digest in `.tar.gz.sha256`. A run builds beside the old
folder and replaces it only when complete; the archive and its digest are likewise renamed into place when
complete. `--dry-run` lists the parts and writes nothing.

**Windows** — `installer/windows/install.ps1`.

| Parameter | Effect |
| --- | --- |
| `-DryRun` | List files, the task and settings; change nothing |
| `-InstallDir`, `-DataDir` | Default `%LOCALAPPDATA%\Programs\TuttiBot` and `%LOCALAPPDATA%\TuttiBot` |
| `-TuttiPath <file or folder>` | Where Tutti is, if its task has another name |
| `-Scheduler <command>` | Stand-in for `schtasks.exe`, used by tests |
| `-Uninstall`, `-RemoveData` | Remove task and program; also remove data and stored secrets |

The task `Tutti Bot` triggers at the user's logon with `InteractiveToken` and `LeastPrivilege` and starts
`TuttiBot.Host.exe run --hidden`, which hides its console window. It restarts the host after a failure. No step asks for elevation.

**macOS** — `installer/macos/install.sh` with `--dry-run`, `--install-dir`, `--data-dir`, `--launch-agents`,
`--launchctl <command>`, `--tutti <file or folder>`, `--uninstall` and `--remove-data`. It writes
`~/Library/LaunchAgents/to.tuttibot.host.plist` with `RunAtLoad` and `KeepAlive` on failure, then bootstraps
it in `gui/<uid>`. It uses no `sudo`.

A LaunchAgent and a scheduled task do not see the shell's `PATH`. The installer writes the absolute path of the
Node it checked to `install.json` beside the host, and `SidecarSupervisor` starts that file.

**Order of each installer.** Check prerequisites, verify the manifest, copy to a new folder, stop the task or
agent, swap folders, register, start. The prerequisites are Tutti (its task or LaunchAgent exists, or
`-TuttiPath` or `--tutti` names it) and Node 22 or later. A missing one is named and nothing changes. An upgrade keeps the
data folder; the host migrates the database at its next start.

**Start.** `Program` takes the `InstanceLock` first. A second host prints that one is running and exits
with code 2 before it opens the database. The port is a setting with default 7420. It is taken when another
program listens on it at a loopback or wildcard address; `PortBinder` checks this first, because macOS lets
loopback be bound over a wildcard listener. The host then logs the conflict, writes it to `startup-error.json`
and exits with code 3; it never picks another port. `tutti-bot open` prints that reason, or says that it
cannot be read if the file is damaged, and the next good start removes the file. After start-up, `CatchUp`
handles each missed timer and research time once (see
[recovery](../recovery/README.md)).

## Requirements

| L2 ID | Refines (L1) | Requirement |
|-------|--------------|-------------|
| `L2-055` | `L1-013` | On Windows an installer must set up the host, UI, sidecar and embedding model for the current user and start the host by a scheduled task at sign-in. |
| `L2-056` | `L1-013` | On macOS an installer must do the same using a per-user LaunchAgent. |
| `L2-057` | `L1-013` | The product must start when the owner signs in, so that Tutti's sign-ins and the credential store are available. |

## Diagrams

### System context

The installer runs once by the owner; the operating system starts Tutti Bot at each sign-in.

![System context — Install on Windows and macOS and start at sign-in](diagrams/c4-context.png)

### Containers

A release package installs the program folder; the data folder is separate and survives upgrades.

![Containers — Install on Windows and macOS and start at sign-in](diagrams/c4-container.png)

### Components

Installer scripts call the operating system through a replaceable command.

![Components — Install on Windows and macOS and start at sign-in](diagrams/c4-component.png)

### Class structure

Start-up is a small set of checks that each have one outcome.

![Class structure — Install on Windows and macOS and start at sign-in](diagrams/class-structure.png)

### Behaviour — install or upgrade

Every check precedes the first change.

![Behaviour — install or upgrade — Install on Windows and macOS and start at sign-in](diagrams/sequence-install.png)

### Behaviour — start with the session

Nothing runs before sign-in; missed work runs once after it.

![Behaviour — start with the session — Install on Windows and macOS and start at sign-in](diagrams/sequence-signin.png)
