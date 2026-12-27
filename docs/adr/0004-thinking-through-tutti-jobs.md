# ADR 0004: Think through short Tutti jobs and measure the delay first

**Status:** Proposed by an agent. The owner has not accepted it.
**Date:** 2026-12-27

## Context

Architecture section 4 cites this record. Tutti calls signed-in agent CLIs, not a model API, so each thinking step is a queued job. The delay has not been measured.

## Decision

- Each thinking, extraction and comparison step is a `custom` job with a JSON `output.schema`, a time limit of 300 s, high priority for chat and normal priority otherwise.
- The host records for every such job the time queued, the time running and the time from the owner's message to the delivered reply.
- The first engineering task is a measurement harness. Automated tests run it against the Tutti test double and check only the host's own overhead. The owner runs it against a real Tutti.
- Proposed acceptable chat reply delay with a free computer: median 20 s, 95th percentile 60 s. These numbers are a target to check, not a measurement.
- The UI shows the message as received at once, and shows Tutti's waiting reason while the job waits.

## Reasons

The architecture names the delay as the first thing to test. A visible state keeps a slow reply from looking lost.

## Consequences

If the measured delay misses the target, the owner decides between accepting it and changing how bots think. A direct model API is outside the architecture.

## Measured on 2026-12-27: the CLIs' share of the delay

Added by an agent. **Tutti's queue time is still not measured**, so the chat reply delay is unmeasured
and the target above is unchecked.

### Method

`node tools/measure-thinking.mjs --cli --model codex=gpt-6.3-astra` starts each CLI directly, with no shell,
in a new empty temporary folder, and times it from start to exit. The prompt is a synthetic price alert.
A run counts only if it ends with valid JSON holding one of the three allowed actions. Each series has
five timed runs.

- **Cold:** a new process whose prompt begins with a unique line, so that a provider can't serve that
  request from an earlier one. It is not a cold boot: the programs were already in the file cache.
- **Warm:** the same request again, after one uncounted identical call.

Three shapes were timed:

| Shape | What it stands for | How the CLI is called |
| --- | --- | --- |
| `tutti` | A job under Tutti's built-in profile | The owner's settings, plugins and default effort. A preamble like Tutti's asks the agent to write the answer file itself. File writing is granted in place of Tutti's unrestricted permissions. |
| `lean` | The fastest direct call | Customisations and tools off (`agy`: sandbox, slash commands off), low effort, answer on stdout |
| `profile` | A job under a lean custom profile | As `lean`, but the answer must still end up in the answer file |

### Versions and machine

| Item | Value |
| --- | --- |
| Claude Code | 2.1.358, model `sonnet` (`claude-sonnet-5-6`); Haiku also in `lean` |
| Codex CLI | 0.180.0, `gpt-6.3-astra`. `tutti` used the owner's effort "persistent" and fast service tier; the others low effort. |
| Antigravity CLI | 1.6.4, "Gemini Carbon (Medium)" from the owner's settings; `lean` and `profile` pass `--effort low` |
| Computer | macOS 26.5.1, Apple M5 Pro, 18 threads, Node 24.22.0 |
| Load | Other jobs were running. The 1-minute load average was about 6 to 12 in series B and C, and up to 15 in series A. |

All three CLIs were signed in, and none reached a usage limit.

### Results

Seconds, median / worst of five. Series B ran when the computer was less busy than in series A.
Series C added the `profile` shape.

| CLI | Shape | Cold, B | Warm, B | Cold, A | Warm, A |
| --- | --- | --- | --- | --- | --- |
| claude | tutti | 5.0 / 5.4 | 4.8 / 5.4 | 4.8 / 4.8 | 4.7 / 5.3 |
| claude | lean | 2.0 / 2.2 | 1.9 / 2.0 | 1.6 / 1.7 | 1.6 / 1.7 |
| claude (Haiku) | lean | 1.8 / 3.8 | 2.1 / 2.4 | 2.6 / 3.8 | 1.9 / 2.4 |
| codex | tutti | 9.4 / 9.7 | 7.7 / 9.5 | 7.8 / 8.9 | 7.5 / 9.5 |
| codex | lean | 4.6 / 4.9 | 4.6 / 6.0 | 3.7 / 6.0 | 3.6 / 4.6 |
| agy | tutti | 16.2 / 42.6 | 15.4 / 17.9 | 13.9 / 38.2 | 15.4 / 21.4 |
| agy | lean | 6.7 / 7.3 | 6.4 / 8.0 | 6.4 / 17.9 | 7.8 / 16.7 |

| CLI | Shape | Cold, C | Warm, C |
| --- | --- | --- | --- |
| claude | profile | 3.2 / 3.4 | 3.7 / 4.1 |
| codex | profile | 4.7 / 5.7 | 5.2 / 6.0 |
| agy | profile | 13.2 / 19.3 | 13.0 / 43.8 |

Every run in these tables gave the expected action.

### What the numbers show

- The `tutti` shape cost about 3 to 10 s more than a lean call. Most of the difference is what gets loaded:
  Claude read about 96,000 input tokens for a `tutti` decision and 1,300 for a `lean` one, Codex about
  30,000 and 10,000.
- Warm is not clearly faster than cold. In `tutti`, "cold" runs still reused most of the provider's cache,
  because the unique line comes after the CLI's own instructions.
- Claude needs a tool call to write the answer file, which adds 1 to 2 s. Codex writes its last message
  to the file itself (`-o`).
- `agy` is the slowest and the least even.

### What this suggests

1. Keep thinking as a Tutti job. Nothing here argues for a second path to the CLIs.
2. Configure `tutti-bot-think` ([ADR 0015](0015-untrusted-content-and-restricted-profiles.md)) on Claude
   first, with Codex as the alternative. Don't use `agy`: it is the slowest, and it can't hold the limits
   ([ADR 0017](0017-research-limits.md)).
3. The proposed 20 s median leaves about 16 s for Tutti with the Claude `profile` shape, and about 15 s with
   the Codex one. Whether the queue fits in that is what the owner's run will show.

Profile arguments for thinking (`tutti-bot-think` on Claude, configured in Tutti as in ADR 0017):

```json
["-p", "{prompt}", "--model", "sonnet", "--effort", "low", "--restricted", "--safe-mode",
 "--strict-mcp-config", "--disable-slash-commands", "--no-session-persistence", "--tools", "Write",
 "--permission-mode", "dontAsk", "--allowedTools", "Edit(.tutti-output)"]
```

For Codex, use the `tutti-bot-research` Codex arguments of ADR 0017 with `"--web-search", "disabled"` in place
of `"--web-search", "live"`.

### Still to measure

Run this against the owner's Tutti, with a client token made for the purpose:

```sh
TUTTI_TOKEN=<token> node tools/measure-thinking.mjs
```

It submits real jobs, `localOnly`, and reports the total time and the queue time. Once the profile is
configured, add `--agents tutti-bot-think` to time it. Without a token it says what is missing. It has been run only against this
repository's test double, never against a live Tutti.

Also not measured: a first run after a reboot, Windows, and longer prompts with memories.
