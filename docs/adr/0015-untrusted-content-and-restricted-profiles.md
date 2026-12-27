# ADR 0015: Contain untrusted content

**Status:** Proposed by an agent. The owner has not accepted it.
**Date:** 2026-12-27

## Context

Architecture section 8 runs research under a restricted agent profile and leaves open whether each CLI can enforce it. Section 4 limits the MVP to the documented client API. The project brief records that the job draft has no field for a profile.

Reading Tutti at commit `c85fea3` adds these facts:

- The draft's `requiredCapabilities` field is documented, and Tutti advertises `agent:<profile>` for each installed profile. A job that requires `agent:<name>` runs with that profile (`JobWorker.ProfileFor`).
- The owner can configure a custom profile under `Tutti:Agents:<name>`. Tutti passes its arguments unchanged.
- If no computer has the profile, the job waits with `missing-capabilities`. It does not fall back to an unrestricted agent.
- The `agent:<name>` naming is in Tutti's requirements (L2-022, L2-028), not in the client API page.

This answers the brief's first open question: the MVP can select a profile. It cannot verify what the profile's arguments enforce.

Two risks remain that section 8 does not name. A thinking job reads research results, files and messages, so it is exposed like a research job. A research agent that can read the web can also send data out inside a web address.

## Decision

1. The owner configures two profiles in Tutti. `tutti-bot-think` has no tools other than writing its output file. `tutti-bot-research` has web reading and writing its output file, and nothing else. Neither has a shell, other file access, connectors or tool servers.
2. Every thinking, extraction, comparison, minutes and research job requires one of these two capabilities. The host never removes the requirement to get a job to run.
3. Research stays off until the owner records that the containment check passed for the configured profile. Tutti Bot supplies the check's instructions. The owner runs it.
4. A research prompt holds only the research question and the watchlist fields needed for it. It holds no memories, contacts, chats or credentials.
5. Text from the web, watched files and senders other than the owner is marked as data with its source. It cannot approve an action, change a purpose, goal or policy, or be saved as something the owner said.
6. An outside action proposed in a wake-up whose prompt held such text asks the owner, whatever the policy or the bot's override says. This narrows the override in section 7, so that the fifth test of section 11 can hold.
7. The untrusted mark stays with a message, memory or record that was made while such text was in the prompt, until the owner confirms it. A research-time wake-up leaves untrusted text out of its prompt. `research.run` proposed in a wake-up that held it asks, because its question could carry private data out.
8. A job that runs on an unrestricted profile, such as a photo edit, also asks when its content came from such text.

## Reasons

A missing profile fails closed. Keeping private data out of research prompts limits what a hostile page can send out. Asking for tainted actions keeps the decision with the owner even if a model is deceived.

## Consequences

The bots cannot think until the owner has configured `tutti-bot-think`. Each CLI's enforcement, its ability to write the output file, and Tutti's detection of a signed-out or limited CLI under a custom profile need testing. Because custom profiles pass the prompt as a command-line argument, and Windows limits a command line to 32,767 characters, the host keeps each prompt within 24,000 characters.

## Tested on 2026-12-27

[ADR 0017](0017-research-limits.md) tried each CLI's arguments directly, outside Tutti. Claude Code and Codex
CLI held the limit for research, with gaps it lists. `agy` did not. It adds that the host replaces `@` in
untrusted text, because Claude Code attaches a file named that way without a tool.
