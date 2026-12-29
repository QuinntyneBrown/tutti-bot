# Install on Windows

## The obstacle
You have a Windows release folder.
What will the install change?
Preview it first with the dry-run switch.
This demo uses synthetic files and temporary folders.
No live Tutti task or user data is touched.

## Preview the release
From the unpacked release, run the shown PowerShell preview command.
The installer checks Node.js 22 or later and finds Tutti's task.
It checks manifest.json and every listed file digest.
The output lists program files, data, Node and the Tutti Bot task.
The last line says Nothing was changed.

## Checks before changes
PowerShell checks that data is outside the replaced program folder.
It names missing Node, missing Tutti, or a damaged release file.
Each preflight failure exits before the scheduler changes anything.
Get a clean package or install the prerequisite, then preview again.

## Install for this Windows user
After reviewing the preview, rerun the same command without -DryRun.
The script copies the complete package into a new staging folder.
It writes install.json with the Node executable path it checked.
Only then does it stop the old task and swap program folders.

## Start at sign-in
Task Scheduler gets a task named Tutti Bot for this user.
Its trigger is Logon, with InteractiveToken and LeastPrivilege.
It runs TuttiBot.Host.exe run --hidden with the separate data path.
At sign-in, the host serves the local UI and API from that data.
The task restarts the host after failure, without elevation.

## Check a successful install
The installer runs the new task and reports success.
It prints the exact TuttiBot.Host.exe open command for this folder.
Run that command to open the local interface and check the host.
The install itself does not send work to Tutti or contact a service.

## Recover from a failed preflight
Suppose Node is missing or one package digest does not match.
The error names Node or the damaged file. Nothing changed.
Install Node 22 or later, or unpack a clean release package.
Then run the dry-run command again before installing.

## Upgrade and preserve data
For an installed copy, preview the shown upgrade command.
After the preview, run the same command without -DryRun.
The program folder is replaced after the new package is staged.
The separate data folder and settings stay in place.
The host migrates the database when it next starts.

## Uninstall with a choice
Preview the shown uninstall command before removing the app.
Running without dry run removes the task and program folder.
Your data remains, including settings and the database.
Add -RemoveData only when you also intend to erase that data folder.
-RemoveData requires -Uninstall and cannot run by itself.

## Remember the boundary
This is a per-user Windows install that starts after sign-in.
It is not a service that starts at the lock screen.
Tests use temporary paths and a recording scheduler.
Preview first. Keep data by default. Check the open command.
