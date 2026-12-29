# Producing one Tutti Bot film

Use PowerShell at the checkout root. Work on one assigned row of [the index](README.md). Keep the workflow and supplied music unchanged. The renderer draws frames directly, so the proof needs no browser or running product. The only HTTP traffic in the Jobs example stays on the repository double's random loopback port.

## Run the disposable example

Use Python 3.12 with kokoro-onnx 0.6.1, NumPy, SoundFile, Pillow 12.1 and fontTools, Node 22+, ffmpeg with libx264 and ffprobe. The production machine already has these. Install only missing local extensions once per checkout.

~~~powershell
# Start at the root of your assigned checkout.
python -c "import kokoro_onnx,numpy,soundfile,PIL,fontTools"
if (!(Test-Path tools/video/.cache/lib/resvg_py)) {
  python -m pip install --only-binary=:all: --target tools/video/.cache/lib brotli==1.2.1 resvg-py==0.6.0
}
node --test tools/tests/tutti-double.test.mjs
$proof = 'tools/video/.cache/00-proof'
New-Item -ItemType Directory -Force $proof | Out-Null
Copy-Item tools/video/00-proof/* $proof
python tools/video/film.py check $proof
python tools/video/film.py render $proof
python tools/video/film.py verify $proof
~~~

The local model must have onnx/model.onnx and voices/af_heart.bin or voices/af_bella.bin together beneath a snapshot in ~/.cache/huggingface/hub/models--onnx-community--Kokoro-82M-v1.0-ONNX/snapshots. No downloads, credentials or remote voices. Default af_heart. Append --voice af_bella to slides and render to switch. Remove only your own ignored scratch files when done.

## Direction contract for journeys 01–60

In Tutti stay in the assigned checkout. Use the active workflow's publication rules instead of the standalone push example below. Only the publisher pushes main. No captions, transcript overlays, subtitle streams or SRT files. Titles, actual UI labels, code and short instructional callouts remain. Never put a transcript in a visual.

Frontier authors each approved record. Fast saves it unchanged as direction.json and writes scriptMd as script.md. The record has approved set to true, scriptMd, slides (the full ordered slide array), capturePlan, and segments. Use one segment per spoken line. Number shots from 1 and restart line numbering at 1 for each shot. Use a unique id per segment. The renderer compares the script and every cue. Example segment for the first line of shot two follows.

~~~json
{
  "id": "02-01", "chapter": "Choose", "shot": 2, "line": 1,
  "text": "Choose Approve.", "emphasis": "Approve",
  "pacing": {"wpm": 145, "style": "Measured, stressing the control"},
  "pauses": {"beforeMs": 100, "afterMs": 300},
  "visualCue": "Focus Approve on entry, click near the end of the shot.",
  "transition": {"effect": "wipe", "durationMs": 320}
}
~~~

Use a phrase exactly as spoken or the literal string neutral. For emphasis isolate the important phrase on a short line. The renderer boosts that line by 12 percent. Kokoro speed is relative to 150 wpm, with 110–190 allowed. Actual word rate depends on pronunciation. Pauses are integer milliseconds from 0 to 3000, added to shot padding. Use hold with durationMs 0 on the opening line and within shots. A later shot may start with a wipe of 100–400 ms. Visual cues are production instructions. The producer maps them to shots, screenshots and focus coordinates and reviews the resulting frames. Use shot boundaries for state changes. Avoid cues that need word-level synchronization.

Set captions to false on the title slide. Each episode needs a screen with click set to true, immediately followed by a screen showing the result in a different PNG. The pointer reaches its target near the end of the first shot. Use actual project test captures with synthetic data. The reference screenshots in docs/video/assets/screens may be reused only when they match the feature and state. Capture new views via repository tests as needed. Include a terminal slide showing up to three short, real lines of relevant source code. Cite its file and context in the outline. Never capture a real inbox, credentials or personal data. Run python tools/video/smoke.py for a disposable renderer check.

## Write the story

Read the mapped issues, designs, architecture, app templates and corresponding tests. In README.md record the audience, question, outcome, limitations, objectives, exact sources and visual assets. Link [the generated run sheet](run-sheet.md) within that episode. Start with a concrete obstacle. Show the exact control, action and visible result. Follow one request through the relevant components, API, events and storage. Show a failure, what survives and what the owner does next. Close on a check the viewer can perform. Separate implemented behavior from plans.

~~~powershell
$episode = 'docs/video/NN-your-slug' # substitute assigned number and topic
New-Item -ItemType Directory $episode -ErrorAction Stop
Copy-Item tools/video/00-proof/* $episode
~~~

Replace all three example files. Save UTF-8 without BOM. In script.md write a single # title then one ## chapter per shot. Each nonblank narration line is one separately spoken caption, at most 68 characters and 1720 pixels. Use short natural phrases with punctuation. Write names as spoken and avoid markup. Each opening line must be unique. The sample clock gives every line its own interval, allows reading time and rounds shot boundaries to 24 fps. Split scenes above 90 seconds. Minimum hold is four seconds.

In slides.json provide one ordered object per chapter. Every object has kind and title. The first is title and the last end. The opening five-node orbit resolves alongside the app's drawn lockup. Interior shots wipe across the frame in Signal. The closing ring frames the takeaway. Keep titles brief. Use | to split the opening title into two lines.

| Kind | Additional fields and direction |
|---|---|
| flow | nodes holds two to four pairs such as [["Bot host","Save wake-up"],["WakeQueue","Queue work"]]. The pulse moves left to right. Split complicated branches into separate shots. |
| jobs | lines holds one to three synthetic job titles. The Node helper creates and reads them on the test double. The 2880 × 1620 reconstruction uses the Jobs heading, tabs and response statuses. Bot name and relative time are illustrative. |
| screen | image names an episode-local lowercase kebab-case PNG, 16:9 and at least 1920 pixels wide. Show successive states in separate shots. |
| exchange | lines holds one to three staggered statements. Use for a question, response and consequence. |
| terminal | lines holds one to three literal commands or observable results in JetBrains Mono. These are displayed only. |

Both jobs and screen require focus and note. For example, use "focus":[0.70,0.70,1.12],"note":"Look for|Succeeded". The first two values are fractions from the left and top of the full image. The third is the final magnification, 1 to 3. Place the ring beside the target. Separate up to four note lines with |. Inspect the crop at the start and end.

For another product surface use synthetic states from the corresponding repository journey test with TuttiBot.TestHost and the Tutti double. Use only project tests for browser work. For example, with the project test dependencies and build already present, run `npx --no-install playwright test --config=tools/video/capture.config.mjs --project=journeys approve.spec.ts`. Substitute the relevant test. The config captures the final state in tools/video/.cache/results at a 1920 by 1080 viewport with 1.5 device scale. Check the state and dimensions before copying an approved PNG into the episode. Never include sign-in links, tokens, personal data or unrelated test output. If browser launch is denied, stop browser attempts and report any required check as blocked.

## Render and inspect

~~~powershell
python tools/video/film.py check $episode
python tools/video/film.py slides $episode
Get-Content "$episode/run-sheet.md"
# Inspect every frames/*.jpg. Open slides.html locally and use arrow keys.
python tools/video/film.py render $episode
python tools/video/film.py verify $episode
$name = Split-Path $episode -Leaf
$movie = "$episode/$name.mp4"
ffprobe -v error -show_entries format=duration,size:stream=codec_name,width,height $movie
ffmpeg -y -loglevel error -ss 2 -i $movie -frames:v 1 tools/video/.cache/spot.png
~~~

Stop on any failed command. Check validates inputs, exercises the double and draws late frames without synthesis. Slides generates the still deck, thumbnail, timing.json and run-sheet.md. Render also writes a narration MP3 and H.264/AAC MP4, mixing only assets/port-of-spain.mp3 with sidechain ducking and fades. It streams raw frames to ffmpeg, budgets bitrate against duration and caches speech by line and voice. Pass multiple folder arguments to share the model in one process. Avoid simultaneous renders in the same checkout.

Verify checks the SHA-256 manifest, dimensions, codecs, duration against the cue sheet, strict 95 MiB ceiling, full decode and mean and peak levels. Re-render after changes. Listen to the mix, including first and last words, music dips and pronunciation. Repeat the frame command at transitions, focus points and final hold. Check labels, contrast, captions and any synthetic claims against sources. Shorten or split dense material and render again.

## Publish

Replace only the two dashes on the assigned row with [Watch](NN-your-slug/NN-your-slug.mp4) and [Outline](NN-your-slug/README.md), substituting the real slug. Keep the three sources, approved PNGs, deck with frames, thumbnail, timing, captions, run sheet, both media and checksums.json. Review the file list before staging. Exclude private files and caches.

~~~powershell
git config --get core.hooksPath
git status --short -uall
git add -- $episode docs/video/README.md
git diff --cached --check
git diff --cached --stat
git diff --cached -- . ':(exclude)*.jpg' ':(exclude)*.png' ':(exclude)*.mp4' ':(exclude)*.mp3'
git commit -m "Publish Tutti Bot journey $name"
git push origin HEAD:main
git ls-remote origin refs/heads/main
git rev-parse HEAD
~~~

Require .githooks and only the assigned paths. On a non-fast-forward fetch origin main and merge origin/main, preserving all published rows. Review any conflicts, verify the episode and index again, then retry normally. Compare the two hashes. On rerun skip only after local verification and confirmation that the same episode files and index entry are present on the fetched remote branch.
