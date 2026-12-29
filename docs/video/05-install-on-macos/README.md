# 05 · Install on macOS

> **Runtime:** about 2½ minutes · **Audience:** macOS Tutti Bot owners · **Prerequisites:** an unpacked macOS release package, Node.js 22 or later, and Tutti installed for this user

**Video:** [05-install-on-macos.mp4](05-install-on-macos.mp4) · [Slides](slides.html) · **Audio:** [05-install-on-macos.mp3](05-install-on-macos.mp3) · **Transcript:** [script.md](script.md) · [Timed run sheet](run-sheet.md)

## Why this video exists
Installing a local host changes files and registers a login agent. This episode shows how to preview those exact changes, what starts at sign-in, and how to recover from a failed preflight or upgrade safely.

## Learning objectives
By the end, the viewer can:
- Preview a macOS install and identify its program, data, Node and LaunchAgent paths.
- Explain how the per-user LaunchAgent starts and restarts the host.
- Recover from a missing prerequisite or damaged release package.
- Upgrade or uninstall while keeping data unless removal is requested.

## Key questions
| Question | What a strong answer includes |
|---|---|
| What does preview do? | Checks Node 22+, Tutti's agent and package digests; lists changes and writes nothing. |
| What starts at login? | `to.tuttibot.host` in `gui/<uid>`, with RunAtLoad and KeepAlive after an unsuccessful exit. |
| Where is data? | `~/Library/Application Support/TuttiBot`, separate from `~/Applications/TuttiBot`. |
| What if preflight fails? | The missing prerequisite or damaged file is named before any file changes or launchctl call. |
| What does uninstall remove? | Agent and program; data remains unless `--remove-data` is supplied. |

## Code / assets on screen
| File | What to show |
|---|---|
| `installer/macos/install.sh` | Flags, prerequisite and manifest checks, staging, LaunchAgent bootstrap and uninstall behavior. |
| `installer/macos/to.tuttibot.host.plist` | Per-user host command, Aqua session, RunAtLoad and KeepAlive. |
| `scripts/install-macos.test.mjs` | Synthetic package, recording launchctl, no-change dry run, preflight failures, upgrade and uninstall preservation. |
| `docs/detailed-designs/platform/install-and-start/README.md` | Package contents, install order, paths and start behavior. |
| `docs/detailed-designs/platform/install-and-start/tests.md` | L2-056 installer scenarios and expected outcomes. |
| `src/TuttiBot.Host/InstallFile.cs` | Saved absolute Node path used because LaunchAgent does not inherit shell PATH. |
| `docs/adr/0001-start-in-the-signed-in-session.md` | Why the host starts in the owner's signed-in session. |
| `docs/video/assets/port-of-spain.mp3` | Supplied original soca bed, ducked under narration. |

## Run sheet
See [run-sheet.md](run-sheet.md) for generated shot timings.

## Demo commands
From the unpacked macOS release package, preview the install:

```sh
installer/install.sh --dry-run
```

Preview an upgrade:

```sh
installer/install.sh --upgrade --dry-run
```

Preview uninstall while retaining data, then explicitly preview data removal:

```sh
installer/install.sh --uninstall --dry-run
installer/install.sh --uninstall --remove-data --dry-run
```

The installer test uses a synthetic release, a temporary home directory and a recording `launchctl`; it never contacts a real service:

```powershell
node --test scripts/install-macos.test.mjs
```

## Pitfalls
A LaunchAgent does not inherit the interactive shell's PATH, so the installer records the absolute Node executable in `install.json`. Installation is for the current user and needs no `sudo`. It starts at desktop sign-in, not at the lock screen. The Windows-hosted test suite skips the five macOS installer cases because bash is not part of Windows; run the same tests on macOS to execute them. This video uses project test fixtures and synthetic paths, not a live Mac install.

## References
- `docs/architecture.md`, sections 2 and 9.
- `docs/specs/L2.md`, L2-056 and L2-057.
- `docs/detailed-designs/platform/install-and-start/README.md` and `tests.md`.
- `docs/issues/248-macos-installer-upgrade-and-uninstall.md`.
- `installer/macos/install.sh` and `installer/macos/to.tuttibot.host.plist`.
- `scripts/install-macos.test.mjs`.
