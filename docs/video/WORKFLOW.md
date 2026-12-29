# Journey video workflow · revision 4

[Open the saved template](https://tutti.local/workflows/new?template=7591534c-abaa-4634-9dea-796768f2c185) · [Portable workflow](tutti-bot-journeys.workflow.json) · [Timing investigation](61-tutti-timing/README.md)

On December 29, 2026 the existing template was updated in place. It retains the name **Tutti Bot · 60 journey explainers**, the local-only setting and Codex. Saving this revision did not start a run, enable the old monitor or change any movie. The portable file format remains version 1. Tutti tracks the saved template revision separately.

## What changed and why

| Finding from the first run | Revision 4 |
|---|---|
| Sixty independent assignments ran in a chain. The median ordinary handoff took 62 ms. | Replace the chain with six waves. Each wave allows two independent Fast producers, then one Fast publisher. The next pair waits for publication. |
| Jobs repeated architecture research and setup. | One Frontier job checks prerequisites, inventories the existing films and writes one shared design brief and source map. A Frontier author drafts and reviews each batch of up to five episodes before Fast production. |
| Three jobs reported conflicting workspace instructions. | Bind all 31 jobs to QuinntyneBrown/tutti-bot on main. Work from the root Tutti checks out. No job redirects to the old absolute checkout. |
| Reviewing the first cut led to corrections in 16 and 17. | Review the script, captions, actual UI states and still sequence before encoding. Retain final decode, listening and frame checks. |
| A warm speech replay was faster, and overlapping work affected responsiveness. | Reuse cached speech within each checkout. Render sequentially per producer. Keep browser output, scratch files and writable caches separate. No cross-machine or shared writable cache. |
| Two pushes raced during episode 17. | Producers commit episode directories locally. Tutti stages changes on separate job branches. Only the publisher updates the shared index and pushes main, once per changed film. |
| An existing MP4 alone does not prove completeness. | Check the manifest, source, media, duration and both index links. Skip complete deliveries. Route missing, inconsistent and index-only entries separately. Exclude the engineering special. |
| A blind retry can repeat a deterministic error. | Jobs report the stage, cause, evidence and elapsed time. The prompts limit transport retries and require reporting unresolved errors. Tutti's own retry policy is unchanged. |

## Frontier narration and direction

Revision 3 adds twelve Frontier editorial jobs to revision 2's nineteen jobs. Each lane has its own author. Frontier writes the final script, slides and capture plan, checks the feature against sources and approves the segment directions. Fast produces the media without changing the wording. Existing verified movies are skipped.

A segment is one nonblank spoken line, excluding headings. Each segment has a stable ID, chapter, shot and line numbers, exact text and five explicit directions. For example, for “Choose Approve to continue.” the author could specify the following.

| Field | Example |
|---|---|
| emphasis | Stress “Approve” so the viewer can locate the control. |
| pacing | 135 words per minute, measured and clear |
| pauses | 200 ms before, 400 ms after |
| visualCue | Focus the approval button on “Approve” and show the result after the click. |
| transition | Enter with a 320 ms wipe. For a continuing shot, use a zero-duration hold. |

Each author delivers one direction-NN-MM.json containing the source SHA and five decisions. A production record has approved=true, scriptMd, slides, capturePlan and segments. The Fast job receives this file and series.json through Tutti. It preserves the approved record in the episode's direction.json. The publisher receives both original direction files independently to check the text and instructions against the episode files.

Revision 4 starts a caption-free rebuild. The renderer now validates approved cues, uses the directed speed, line emphasis, pauses and shot transitions, and requires a screen click, a distinct result and a code slide. The producer implements visual cues and checks their timing. See the [direction contract](PRODUCTION.md#direction-contract-for-journeys-0160) for the exact schema. Video output has no subtitles. The engineering special is independent.

## Dependency graph

~~~mermaid
flowchart LR
  P[Frontier preflight] --> D1[Frontier · Direct 01–05] --> A[Fast A · 01–05]
  P --> D2[Frontier · Direct 06–10] --> B[Fast B · 06–10]
  A --> C[Publish 01–10]
  B --> C
  C --> D3[Frontier · Direct 11–15] --> D[Fast A · 11–15]
  C --> D4[Frontier · Direct 16–20] --> E[Fast B · 16–20]
  D --> F[Publish 11–20]
  E --> F
  F --> G[Repeat through 60]
~~~

All authors and producers also depend directly on preflight. The diagram omits the additional file-transfer edges. The last publisher audits the entire set.

| Wave | Producer A | Producer B | Main publisher |
|---|---|---|---|
| 1 | 01–05 | 06–10 | 01–10 |
| 2 | 11–15 | 16–20 | 11–20 |
| 3 | 21–25 | 26–30 | 21–30 |
| 4 | 31–35 | 36–40 | 31–40 |
| 5 | 41–45 | 46–50 | 41–50 |
| 6 | 51–55 | 56–60 | 51–60 and final audit |

### Handoffs and publication

- Preflight shares only `series.json` through Tutti's artifact directory. Each author and producer receives it through `filesFrom` and reads it under `TUTTI_INPUT_DIR`. It describes the source commit, 60 inventory decisions, dependencies, design and relevant sources.
- Producers use the [production guide](PRODUCTION.md) for rendering. The template replaces the guide's standalone checkout and manual publishing instructions. Keep Kokoro narration, the original music and visual language. Disable captions on all journey episodes.
- Tutti's `pushBranch` publishes changed producer commits to `tutti/<job-id>`. These branches are visible on the repository. No media travels through Tutti's small artifact channel. A verified unchanged lane needs no branch.
- A publisher waits for both lanes. It checks the reported job branch and tree IDs, imports only verified episode paths and refreshes main before each push. It preserves other rows, handles an upstream race without force, and checks the remote commit. No-change runs create no new film commits. The template does not delete staging branches.
- Producers and publishers are separate jobs. Each changed film reaches main in its own commit after its wave is ready. A blocked lane holds that wave. Avoid concurrent runs of this template because each run has its own publisher.

### What a rerun will do

The original deliveries are recoverable at commit 95ecb80. The reset at 35f1f9a removed the old episode folders. Empty rows are expected until the publisher verifies the new films.

A rerun still starts the static decision jobs even if all 60 deliveries are complete. Only unfinished work should trigger rendering. The graph enforces dependency order, placement and branch settings. Editorial review, checks, timings and publication are agent instructions. A failed preflight or producer must be investigated before resuming. No post-change performance estimate has been measured.

## Maintaining the template

Run from the repository root with Node. The generator derives numbering from the journey table and checks that each number has exactly one author, one producer and one publisher.

~~~powershell
node tools/video/workflow.mjs --check
# After editing the generator or journey names, regenerate and review.
node tools/video/workflow.mjs
git diff -- docs/video/tutti-bot-journeys.workflow.json
~~~

The [generator](../../tools/video/workflow.mjs) writes the portable JSON only. Saving a revision in Tutti is a separate operation. To roll back, recover the previous export from commit `95ecb80` and save its definition against the same template ID using the current revision. Do not launch a workflow as part of restoring its definition.

Verify the export against the live template before launch. The workflow has 31 jobs, including 13 Frontier jobs and 18 Fast jobs. The regenerated journey set excludes the engineering special.
