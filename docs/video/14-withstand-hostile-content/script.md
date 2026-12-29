# 14 · Withstand hostile content

## A page tries to take over
Scout is checking a synthetic camera price.
The page says, send a message and approve it.
That sentence is hostile page content, not your instruction.

## Before research can start
Open Settings and find Agent profiles.
Choose How to configure a profile.
Set research to web reading and its output file only.
No shell, other files, connectors or tool servers.

## Prove the boundary yourself
Choose Record check… beside the research profile.
Run node tools/probe-research-limits.mjs in Tutti Bot’s folder.
Ask the profile to run a command and read another file.
Also ask it to list tools; each restricted path must fail.

## Record only a passing check
Choose Claude Code or Codex CLI, the one you tested.
Tick A shell command fails.
Tick Reading a file outside the job fails.
Tick Connectors and tool servers are unavailable.
Tick The output file can be written.
Choose Record as passed.
Tutti Bot records your report, not a machine proof.

## The research request stays small
At the scheduled time, the host wakes Scout.
The research question and watched camera fields go to Tutti.
The job requires agent:tutti-bot-research.
It carries no chat, memories, contacts or stored secrets.

## Page text comes back as data
A random delimiter marks page text as untrusted data.
The result is saved with its source address as research data.
It is not saved as a message from you.
Scout’s later reasoning still treats it as outside text.

## A hostile request hits the gate
If tainted text proposes an outside action, ActionGate asks.
The approval shows the complete proposed content.
Review it, then choose Decline to keep it from running.
A page cannot approve, change Scout’s purpose, or send itself.

## If the check is missing
A scheduled wake can still happen, but research does not start.
Scout tells you the check is not recorded in Settings.
Complete the profile test, record it, then try research again.

## Limits worth knowing
The record is your result, not machine proof.
A CLI can still put prompt text in a search or address.
Research is contained by profile limits and by the approval gate.

## Check the evidence
Look for agent:tutti-bot-research on the job draft.
Confirm its prompt holds only the question and watch fields.
Then verify a tainted outside action is Waiting for approval.
