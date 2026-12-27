# Test scenarios: Install on Windows and macOS and start at sign-in

Design: [README.md](README.md). Levels and shared fixtures are in [testing.md](../../testing.md).

## L2-055: Install and start on Windows

| Scenario | AC | Level | Arrange and act | Expected |
| --- | --- | --- | --- | --- |
| TS-055-1 | 1 | I | Run `install.ps1 -DryRun` with temporary folders and a recording scheduler | Output names each file, the task and each setting; folders stay empty and the scheduler has no call |
| TS-055-2 | 2 | I | Install into a temporary folder with a recording scheduler; read the task definition | Logon trigger for the current user, `LeastPrivilege`, no elevation request |
| TS-055-3 | 3 | I | Install with a `PATH` holding no Node, then with no Tutti | The run names the missing item, exits non-zero and changes nothing |
| TS-055-4 | 4 | I | Install version A, seed data, install version B, start the test host on the data | Data and settings remain; the schema is at version B |
| TS-055-5 | 5 | I | Uninstall without `-RemoveData`, then inspect | Task removed and program folder gone; data folder unchanged |

## L2-056: Install and start on macOS

| Scenario | AC | Level | Arrange and act | Expected |
| --- | --- | --- | --- | --- |
| TS-056-1 | 1 | I | Run `install.sh --dry-run` with temporary folders and a recording `launchctl` | Each file, the agent and each setting are listed; nothing is created and no call is made |
| TS-056-2 | 2 | I | Install with temporary folders and the recording `launchctl`; read the plist and `install.json`; start the test host with a minimal `PATH` | `RunAtLoad`, the host path, a `bootstrap gui/<uid>` call and no `sudo`; the sidecar starts from the saved Node path |
| TS-056-3 | 3 | I | Install with Node absent from `PATH` | The run names Node 22, exits non-zero and creates nothing |
| TS-056-4 | 4 | I | Upgrade, then uninstall, then uninstall with `--remove-data` | Data survives the first two and is removed only by the third |

## L2-057: Start with the owner's session

| Scenario | AC | Level | Arrange and act | Expected |
| --- | --- | --- | --- | --- |
| TS-057-1 | 1 | I | Inspect the task and agent definitions; run no sign-in | Both trigger at the user sign-in only; no system service or boot trigger exists |
| TS-057-2 | 2 | I | Seed missed wake-ups and a due research time; start the test host with a fake sidecar | Host and sidecar run; each missed item is handled once |
| TS-057-3 | 3 | I | Start a second host on the same data folder | It exits with code 2; the database file is not opened for writing |
| TS-057-4 | 4 | I | Listen on a free port, set it as the host port and start | The host reports the conflict, exits with code 3 and listens nowhere |
