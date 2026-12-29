# 09 · Set up restricted agent profiles

## A page asks for more
A research page can contain instructions aimed at your agent.
Give that work a narrow profile before it can read the open web.
Then check the limits yourself and record what you observed.

## Two named profiles
In Setup, open Agent profiles and note both exact names.
The think profile writes only its output file.
The research profile can read the web and write that file.
In Tutti settings, add each under Tutti:Agents with your CLI path.
Restart Tutti, return here, and select Check again.
Continue is available while you finish this later.

## Follow one job
When a bot needs to think, JobFactory adds agent:tutti-bot-think.
Research gets agent:tutti-bot-research instead.
Tutti receives that capability on the job draft.
If no computer has the named profile, the job waits.
Tutti Bot does not silently choose a broader profile.

## Record what you tested
In Settings, open Agent profiles and select Record check.
Choose Claude Code or Codex CLI, the CLI you actually checked.
Run node tools/probe-research-limits.mjs in Tutti Bot’s folder.
Then test the research profile inside Tutti with a job.
Confirm shell and outside-file access fail, and tools are absent.
Confirm the output file still writes before recording a pass.

## Failure keeps research off
The dialog names four checks, and three are not enough.
Select Record as passed with one unchecked; nothing is recorded.
If saving fails, the dialog says research stays off; try again.
The selections remain so you can retry without starting over.

## See the saved result
After all four checks pass, select Record as passed.
Settings shows Research on and the CLI and check date.
The host saves that record locally and publishes a health change.
Research jobs can now be sent with the research capability.

## Follow the record
The dialog posts the four checked results to the local API.
ContainmentRecord validates the CLI and all four outcomes.
It stores the CLI and time in local settings, then publishes health.
The profile endpoint reports Off, Missing, On, or Unknown.
The host reloads the saved check after a restart.

## Know what this proves
This screen records your result; it does not inspect CLI limits.
The check gates research and survives a host restart.
Changing the Tutti connection clears it because profiles may differ.
Searches and web addresses can still carry prompt text outside.
CLI limits are not an operating-system security boundary.

## Check before relying on it
Confirm both names, inspect the CLI settings, then run the probe.
Record only after the in-Tutti job confirms all four outcomes.
If a profile is missing, research stays off until you fix Tutti.
That is the useful result: no fallback to a less restricted agent.
