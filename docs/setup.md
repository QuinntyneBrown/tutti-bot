# Set up Tutti Bot

Start with the [quick start](../README.md#quick-start), and read [Privacy](privacy.md) before you enter personal
information.

## Connect to Tutti

Setup opens at your first sign-in. You can also go to <http://127.0.0.1:7420/setup>.

1. In Tutti, select **Clients & network**. Under **Clients**, select **New client**, name it "Tutti Bot" and
   select **Create token**. Tutti shows the token once.
2. In Tutti Bot, enter Tutti's address, such as `https://localhost:7443`, and the token. Plain `http` works only
   for a Tutti on this computer. For `https`, this computer must trust Tutti's certificate.
3. [Configure the agent profiles](#configure-the-agent-profiles).
4. Acknowledge what leaves your computer. Tutti Bot sends no job before you do.
5. Create your first bot.

Tutti Bot stores the token in Windows Credential Manager or macOS Keychain. It uses
[Tutti's client API](https://github.com/QuinntyneBrown/tutti/tree/main/docs/client-api).

## Configure the agent profiles

You configure two profiles in Tutti, under `Tutti:Agents` in its settings file.

| Profile | May do | Used for |
| --- | --- | --- |
| `tutti-bot-think` | Write its output file | Replies and memory. Required. |
| `tutti-bot-research` | Read the web and write its output file | Research. Optional. |

Neither profile gets a shell, other file access, connectors or tool servers.

In Tutti Bot, open **Settings** > **How to configure a profile** to copy the settings for Claude Code or Codex
CLI. Replace the CLI path with yours, then restart Tutti. Put these profiles last in Tutti's agent priority, so
that your other jobs don't use them. Setup shows a profile as "Checked with the first job" until a job needs it.

## Turn on research

Research stays off until you record a containment check.

1. Read [ADR 0017](adr/0017-research-limits.md), which lists what each CLI does and doesn't enforce.
2. In **Settings**, select **Record check** for the research profile and follow the steps. They include running
   `node tools/probe-research-limits.mjs`, which calls your signed-in CLIs, uses their quota and can take about
   half an hour. Its `control` profiles run commands that write canary files in a temporary folder.
3. Record a pass only if all the checks hold. Run the check again after you update the CLI.

Then add research times on a bot's **Limits** screen.

## Memory

A bot reads a chat for memories after 10 minutes of quiet. This needs the embedding model, which
`npm run fetch:model` downloads into `models/`. Check **Health** for indexing delays.
Use **Memories** to review, correct or delete saved facts. See [Privacy](privacy.md#delete-your-data)
for what remains after deletion.

## Data folder and port

| System | Default data folder |
| --- | --- |
| Windows | `%LOCALAPPDATA%\TuttiBot` |
| macOS | `~/Library/Application Support/TuttiBot` |

To use another folder or port:

```sh
npm start -- --data ../tutti-bot-try --port 7421
npm run open -- --data ../tutti-bot-try
```

Secrets in the credential store are **not** separated by data folder. Connecting from a trial folder can replace
the token that your usual folder uses.

To print a sign-in link without opening a browser, use `npm run open -- --print`.

## Install to start at sign-in

The installer has been tested with stand-ins. It copies the program and adds a sign-in task (Windows) or LaunchAgent (macOS) for
your user. It needs Node.js and an installed Tutti, and no elevation. Preview with a dry run first.

1. Build a package. Name your platform: `win-x64`, `win-arm64`, `osx-x64` or `osx-arm64`.

   ```sh
   npm run fetch:model
   npm run package -- win-x64
   ```

2. Unpack the archive from `dist/packages`, and open a terminal in the unpacked folder.
3. Preview, then install.

   Windows:

   ```powershell
   powershell -ExecutionPolicy Bypass -File installer\install.ps1 -DryRun
   powershell -ExecutionPolicy Bypass -File installer\install.ps1
   ```

   macOS:

   ```sh
   installer/install.sh --dry-run
   installer/install.sh
   ```

The installed program goes in `%LOCALAPPDATA%\Programs\TuttiBot` on Windows or `~/Applications/TuttiBot` on
macOS. Tutti Bot starts when you sign in, not before. To sign in to the web app, run `TuttiBot.Host open` from
that folder.

There is no uninstaller yet.
