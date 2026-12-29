# Where did the fifteen minutes go?

[Watch the 3m 20s film](61-tutti-timing.mp4) · [Open the interactive timing report](report.html) · [Slides](slides.html) · [Transcript](script.md) · [Audio](61-tutti-timing.mp3) · [Captions](captions.srt) · [Run sheet](run-sheet.md)

For engineers and operators deciding how to produce the next set of films. Open report.html locally and use the tabs or arrow keys. The film walks through this offline report, the actual synthetic approval screen from episode 17 and excerpts of the worker code. The report contains measured data, not a recording of an authenticated dashboard. No login is needed.

## Finding

**The template made a complete editorial assignment the unit of scheduling, then put all 60 assignments in a single chain.** Each Fast job had to understand the feature, prepare a story, run or inspect tests, build slides, synthesize speech, inspect frames, correct mistakes and publish. A direct replay starts with approved inputs. The comparison also mixes longer tutorials with shorter films and measures one group by its commit spacing. No measured result here establishes a fixed Tutti slowdown factor.

The highest priority is to remove contradictory workspace instructions. Next, move review ahead of expensive renders and decouple independent episodes. Keep one publisher. Changing scheduler polling intervals is low priority for this workload.

### Three clocks on December 29, 2026

| Measurement | Result | What it includes |
|---|---:|---|
| Fast jobs 01–17, successful executions | 11m 32s mean, 11m 57s median | Start through completion, including work performed by the agent |
| Full production window | 01:42:41–05:14:02 Toronto, about 12m 26s per film | First attempt through film 17, including three failed jobs and recovery |
| Ordinary job handoffs | 62 ms median, 117 ms max | Previous successful completion to next start, excluding the two intervening failed executions |
| Other batch, 45 down through 25 | 461 seconds across 20 commit intervals, 23.05 s mean | Git author times from 05:06:01 to 05:13:42, not individual production durations |

[Job data](jobs.csv) covers all 17 consecutive successful executions, including replacements. The 14 ordinary gaps sum to **0.926 s**. That is a bound on observed serial dead time between these jobs. It says little about time spent inside each job, scheduling under saturation or a different workload. The first setup job and its unsupported Fable model retries are outside the sample. The successful film jobs used gpt-6-luna. The output token counter correlates with job duration (Pearson r ≈ 0.95, n = 17). This is descriptive. Complex assignments can increase both. These counters cannot separate inference, tools, cached input or network delays.

### Reconstructing the long jobs

Timestamps below use the local job output stream. Agent reports give upper bounds on when work finished. Individual commands can overlap. Disk timestamps describe the last write only.

| Event | Film 16 | Film 17 |
|---|---|---|
| Started | 04:43:33 | 04:58:29 |
| Early evidence | Browser test reported by 04:44:55, directory issue at 04:46:31 | Checked stale-tab behavior by 04:59:38, browser capture reported by 05:02:32 |
| Slides command | 04:48:39 | 05:04:40 |
| Render command | 04:52:06 | 05:05:29 |
| First successful cut reported | 04:53:17 | 05:07:17 |
| Revision | Corrected which approval was selected first | Moved a screenshot that disclosed the result too early |
| Publication | Push confirmed by 04:57:33 | Rejection at 05:12:56, reconciled by 05:13:44 |
| Completed | 04:58:29, 895.65 s | 05:14:02, 932.52 s |

Film 16 had about 513 seconds before the first observed render command, 71 seconds from command to first success report and 312 seconds afterward. Film 17 had about 420, 108 and 405 seconds respectively. Those first intervals include slide preparation and speech. The final intervals include revisions, additional rendering, checks and publication. Calling the first eleven minutes of film 16 pure research based on its final script timestamp was incorrect. The output snapshots contain 48 and 54 command lines beginning with a dollar sign respectively. These are indicators of repeated tool work, not unique process counts.

### Why the direct batch looked faster

Using [the pinned film tree](https://github.com/QuinntyneBrown/tutti-bot/tree/0dc1b14/docs/video), group by episode number and read the last out time, shot count and cue count in each timing.json.

| Median | Tutti 01–17 | Other batch 25–45 |
|---|---:|---:|
| Playback seconds | 136.33 | 45.17 |
| Shots | 9 | 5 |
| Spoken cues | 39 | 13 |
| Top-level PNG files | 1 | 0 |

The other group published in descending order while the first Tutti subworkflow was still on films 16 and 17. The two groups have different topics and amounts of material. A PNG count measures file inventory, not quality. No comparable direct start log was available for the second group. A backlog of finished files can be committed quickly. Treating a 23-second commit interval as the cost of creating one film would be misleading.

### Direct replays on the same machine

| Existing inputs | Playback | First pass | Second pass |
|---|---:|---:|---:|
| 16 · Approve changed content again | 121.125 s | 159.03 s | 41.07 s |
| 25 · Act on new files | 45.500 s | 98.59 s | 61.87 s |

[Replay procedure](replay.py) times a fresh Python process through film.py render and its verification. The first pass of 16 started with no line WAVs. The same worktree then ran 16 again, followed by 25 twice, so shared lines could already be cached for 25. Each invocation rebuilt the deck, audio mix, frames and video. Both passes of 16 produced 4,909,202-byte movies. Published inputs had already been written, reviewed and tested. These runs exclude authoring, repository exploration and publication. They do not measure the scheduler tax. Two trials per film cannot isolate caching from load, thermal behavior or filesystem effects.

The 12-core Snapdragon X machine had about 15.6 GiB usable RAM. Other work, including a Tutti film job, overlapped. The five-minute observer missed its 05:21 check during this test and recovered at 05:27:54. An HTTPS probe timed out at eight seconds and a later probe returned 200 in 7.7 seconds. This warrants profiling under concurrency. It does not establish that the service, memory pressure or encoder caused those delays. The episode 16 and 17 records predate these replays.

## Architecture and failure modes

The reviewed [Tutti source](https://github.com/QuinntyneBrown/tutti/tree/4a1b61effa3dfcc7c865a49c1b7c1efd2a313089/backend/src/Tutti.Node) was read-only. The installed node reported 0.1.286. Exact binary-to-source equivalence was not established.

1. **Template topology.** [The workflow](../tutti-bot-journeys.workflow.json) has a Frontier setup, three ordered child workflows and 20 chained Fast cards per child. Each later card depends on its predecessor. The independent film width is one even though the dashboard showed eight slots. Local-only placement limits eligible machines. It does not set the width to one.
2. **Dependency resolution.** [WorkflowProgress.cs](https://github.com/QuinntyneBrown/tutti/blob/4a1b61ef/backend/src/Tutti.Node/Workflows/WorkflowProgress.cs#L57-L66) resolves earlier jobs. [Lines 170–190](https://github.com/QuinntyneBrown/tutti/blob/4a1b61ef/backend/src/Tutti.Node/Workflows/WorkflowProgress.cs#L170-L190) set initial status and store DependsOn. An unsatisfied predecessor prevents a downstream film becoming runnable. Changing worker capacity alone cannot remove a graph edge.
3. **Worker lifecycle.** [FillSlots](https://github.com/QuinntyneBrown/tutti/blob/4a1b61ef/backend/src/Tutti.Node/Worker/JobWorker.cs#L325-L358) repeatedly picks eligible work until it reaches capacity or runs out. [RunAsync](https://github.com/QuinntyneBrown/tutti/blob/4a1b61ef/backend/src/Tutti.Node/Worker/JobWorker.cs#L575-L685) prepares the workspace and inputs before recording JobStarted, then constructs a prompt and agent request. [AgentRunner](https://github.com/QuinntyneBrown/tutti/blob/4a1b61ef/backend/src/Tutti.Node/Worker/AgentRunner.cs) starts the CLI. New cards repeat discovery and verification. A Fast model selection does not constrain the number of commands, revisions or test runs.
4. **Workspace contract.** The [worker preamble](https://github.com/QuinntyneBrown/tutti/blob/4a1b61ef/backend/src/Tutti.Node/Worker/JobWorker.cs#L1063-L1068) confines work to the assigned directory. The template hardcodes a different shared checkout without a repository binding. Failed jobs 01, 07 and 13 explicitly reported that conflict. Their failed attempts ran roughly 305, 21 and 23 seconds. Delays to replacement starts were roughly 232, 120 and 210 seconds. Together these windows cost about 15 minutes, or 7% of the observed production window. A retry succeeding does not resolve the policy conflict.
5. **Media pipeline.** [film.py](../../../tools/video/film.py) calls speech while constructing slides. [audio.py](../../../tools/video/audio.py) caches a WAV per voice and line. A changed line needs synthesis. The render pass redraws every frame and sends raw RGB to FFmpeg. For 16 that is 2,907 frames and about 16.8 GiB of pipe traffic before compression, not disk usage. Verification hashes assets, probes both streams and decodes the movie. The same paths are reused for each episode across retries. Parallel workers sharing capture.config.mjs output, the Git index, model bank or episode folder could collide.
6. **Publication.** Each agent edits the same index and pushes main. Film 17 hit a non-fast-forward rejection while other films landed. The agent reported the failure and recovery 48 seconds apart. Multiple writers increase conflict exposure even with separate clones.

## Recommended changes and experiment

| Priority | Change | How to test it |
|---|---|---|
| First | Bind the repository through Tutti and use workspace-relative paths. Validate model availability, hook setup, dependencies and artifact limits before fan-out. | A fresh worker can read sources, create a proof and publish to a disposable branch without escaping its workspace. No workspace blockers. |
| First | Generate one source packet per journey. Batch related drafts and review screenshot order and assertions before rendering. | Compare tool calls, first-pass acceptance, missing UI actions and factual errors. Keep the tests that caught errors in 16 and 17. |
| Next | Replace the chain with two independent lanes after setup. Isolate worktrees, capture targets and scratch files. Use read-only shared model assets and atomic writes for any shared cache. | Record resident memory, paging, request latency and sustained verified output. Try three only if throughput rises without degrading the host. |
| Next | Give one publisher ownership of the index and branch. Validate hashes, full decode, audio and captions before each individual commit. Recheck upstream before pushing. | Test concurrent completions, a stale branch, and replay of a completed job. Require exactly one verified published film per journey. |
| Next | Emit per-stage timestamps and classified errors. Retry transient network failures with a limit. Route deterministic failures back for repair. | Track ready-to-claim, checkout, command count, speech misses, frame generation, encode, verification, push and recovery separately. |

For a causal comparison, pin the source, tool versions, voice and inputs. Run the exact same deterministic rendering command through a Tutti job and locally, with the same workspace layout. Alternate order for at least five pairs each with fresh and populated caches. Repeat at one and two workers. Keep editorial trials separate and use the same acceptance checklist. Report paired elapsed differences, median and range, resource utilization, failures and accepted films per hour. Label any model or hardware change. No speedup projection is justified until that test is complete.

## Reproduce and inspect

From the repository root, follow [the production guide](../PRODUCTION.md). Use a clean, disposable checkout with the original episode inputs restored from commit 95ecb80 for the replay. The [timing report](report.html) works offline. The [capture test](capture.mjs) opens that local file in Chromium and clicks each tab. The film draws the cursor over captured states. The expired screen is the original [journey 17 test image](expired-state.png). Code excerpts are shortened and wrapped for the screen.

~~~powershell
$episode = 'docs/video/61-tutti-timing'
python "$episode/analyze.py"
python "$episode/replay.py"
node "$episode/capture.mjs"
python tools/video/film.py check $episode
python tools/video/film.py render $episode
python tools/video/film.py verify $episode
~~~

Job data comes from the local owner workflow and job views, including timestamped output snapshots. Only numeric measurements and selected event descriptions are retained. The first sample begins after setup. The report excludes later and still-running jobs. It does not require a live Tutti instance to replay.
