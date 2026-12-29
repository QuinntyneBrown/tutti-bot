# Install on macOS

## Before you install
Your Mac has a release package.
You want to know what it will change.
Preview it with the dry-run option.
We use synthetic files and temporary paths here.
No real service or personal data is involved.

## Preview the package
From the unpacked release, run installer/install.sh --dry-run.
The installer checks for Node.js 22 or later.
It checks that Tutti is installed for this user.
It verifies the macOS package manifest and file digests.
Then it lists program, data, agent and Node paths.
The final line says, Nothing was changed.

## Follow the install
The script copies the release into a staging folder first.
It records the checked Node path in install.json.
It fills the LaunchAgent template with host and data paths.
Program files and owner data stay in separate folders.

## Start at sign-in
The agent label is to.tuttibot.host.
It loads in your gui user domain.
RunAtLoad starts it when your desktop session loads.
KeepAlive restarts it after an unsuccessful exit.
It runs as you, without sudo or a system daemon.
That session can reach Tutti's sign-in and your Keychain.

## Complete and check
After previewing, run installer/install.sh for this user.
The installer stages files before stopping the old agent.
Then it swaps the program and bootstraps the new agent.
It prints that Tutti Bot is installed and runs.
Check manually with the printed TuttiBot.Host open command.

## If preflight fails
Missing Node.js 22 or Tutti's agent is named clearly.
The installer exits before changing files or calling launchctl.
Install the missing prerequisite, then preview again.
If a digest fails, get a clean release package.

## Upgrade without losing data
Preview with installer/install.sh --upgrade --dry-run.
Then run installer/install.sh --upgrade to replace the program.
The separate Application Support folder and settings remain.
Database migration happens when the host starts.

## Remove the app, keep its data
Preview with installer/install.sh --uninstall --dry-run.
Then run installer/install.sh --uninstall to remove the app.
Your data stays in Application Support by default.
Use --remove-data only when you want that folder deleted.

## Remember the boundary
The agent starts after desktop sign-in, not at the lock screen.
If launchd cannot start it, the installer reports that clearly.
It will start at your next sign-in.
Check the data folder's launchd.log if needed.
Preview first, then check the host's open command.
