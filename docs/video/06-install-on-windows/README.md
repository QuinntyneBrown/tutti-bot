# 06 · Install on Windows

> **Runtime:** about 3 minutes · **Audience:** Windows Tutti Bot owners · **Prerequisites:** an unpacked Windows release package, Node.js 22 or later, and Tutti installed for this user

**Video:** [06-install-on-windows.mp4](06-install-on-windows.mp4) · [Slides](slides.html) · **Audio:** [06-install-on-windows.mp3](06-install-on-windows.mp3) · **Transcript:** [script.md](script.md) · [Timed run sheet](run-sheet.md)

## Why this video exists
A Windows install changes program files and registers a per-user logon task. This walkthrough shows the preview, the first start, the separation between program and owner data, and the safe upgrade and uninstall choices.

## Learning objectives
By the end, the viewer can:
- Preview a Windows release and identify each prerequisite and planned change.
- Explain how the per-user scheduled task starts the hidden host at sign-in.
- Recover from a named preflight failure without changing the install.
- Upgrade while preserving data, or explicitly choose data removal at uninstall.

## Key questions
| Question | What a strong answer includes |
|---|---|
| What does `-DryRun` do? | Checks prerequisites and package digests, lists changes, writes nothing. |
| What starts Tutti Bot? | The `Tutti Bot` task at this user's logon with `InteractiveToken` and `LeastPrivilege`. |
| Where does data live? | `%LOCALAPPDATA%\TuttiBot`, outside `%LOCALAPPDATA%\Programs\TuttiBot`. |
| What happens after a failed check? | The installer names the missing prerequisite or damaged file before scheduler or file changes. |
| What does uninstall keep? | Task and program are removed; data remains unless `-RemoveData` is paired with `-Uninstall`. |

## Code / assets on screen
| File | What to show |
|---|---|
| `installer/windows/install.ps1` | Flags, preflight, manifest validation, staging, scheduled task XML, upgrade, uninstall. |
| `scripts/install-windows.test.mjs` | Temporary synthetic package, recording scheduler, preview, failures, upgrade and uninstall cases. |
| `docs/detailed-designs/platform/install-and-start/README.md` | Windows paths, task behavior, shared installer order and upgrade data boundary. |
| `docs/detailed-designs/platform/install-and-start/tests.md` | L2-055 scenarios and expected outcomes. |
| `docs/architecture.md` | Sections 2 and 9: host responsibilities and per-user Windows startup. |
| `docs/video/assets/port-of-spain.mp3` | Supplied original soca music bed mixed under narration. |

## Run sheet
See [run-sheet.md](run-sheet.md) for generated shot timings.

## Demo commands
From the unpacked release package, preview installation:

```powershell
powershell -ExecutionPolicy Bypass -File installer\install.ps1 -DryRun
```

After reviewing the output, install for this user:

```powershell
powershell -ExecutionPolicy Bypass -File installer\install.ps1
```

Preview and perform an upgrade:

```powershell
powershell -ExecutionPolicy Bypass -File installer\install.ps1 -Upgrade -DryRun
powershell -ExecutionPolicy Bypass -File installer\install.ps1 -Upgrade
```

Preview uninstall, keep data by default, or explicitly request data removal:

```powershell
powershell -ExecutionPolicy Bypass -File installer\install.ps1 -Uninstall -DryRun
powershell -ExecutionPolicy Bypass -File installer\install.ps1 -Uninstall
powershell -ExecutionPolicy Bypass -File installer\install.ps1 -Uninstall -RemoveData
```

The focused test uses a synthetic release, temporary folders and a recording task scheduler:

```powershell
node --test scripts/install-windows.test.mjs
```

## Pitfalls
The task runs at user sign-in, not before sign-in at boot. An upgrade needs an existing `install.json` in the install folder and preserves the separate data folder; the host migrates the database when it starts. `-RemoveData` is accepted only with `-Uninstall`. The project test never changes the real task list or a real user data folder.

## References
- `docs/architecture.md`, sections 2 and 9.
- `docs/specs/L2.md`, L2-055 and L2-057.
- `docs/detailed-designs/platform/install-and-start/README.md` and `tests.md`.
- `docs/issues/247-windows-installer-upgrade-and-uninstall.md`.
- `installer/windows/install.ps1`.
- `scripts/install-windows.test.mjs`.
