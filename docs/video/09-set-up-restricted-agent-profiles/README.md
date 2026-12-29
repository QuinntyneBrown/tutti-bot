# 09 · Set up restricted agent profiles

> **Runtime:** about 2:51 · **Audience:** Tutti Bot owners configuring agent CLIs · **Prerequisites:** Tutti Bot connected to Tutti; a supported Claude Code or Codex CLI profile configured for testing

**Video:** [09-set-up-restricted-agent-profiles.mp4](09-set-up-restricted-agent-profiles.mp4) · [Slides](slides.html) · **Audio:** [09-set-up-restricted-agent-profiles.mp3](09-set-up-restricted-agent-profiles.mp3) · **Transcript:** [script.md](script.md) · **Timed run sheet:** [run-sheet.md](run-sheet.md)

## Why this video exists
A web page can contain hostile instructions. This walkthrough shows the two named Tutti agent profiles, how the host binds work to them, and how the owner tests and records the research profile before research is allowed. The visible status is an owner-recorded check, not a technical inspection by Tutti Bot.

## Learning objectives
By the end, the viewer can:
- Identify the exact `tutti-bot-think` and `tutti-bot-research` profile names and their intended permissions.
- Find the Agent profiles setup step and the Settings containment check.
- Run the provided probe and an in-Tutti test before recording four outcomes.
- Recognize incomplete and failed saves, and recover without enabling research.
- Explain how a saved check gates research and what it does not prove.

## Key questions
| Question | What a strong answer includes |
|---|---|
| Which profile does each job need? | Thinking, extraction, comparison and minutes require `agent:tutti-bot-think`; research requires `agent:tutti-bot-research`. |
| What must be tested? | Shell command fails; reading outside the job fails; connectors and tool servers are unavailable; output file can be written. |
| What happens with fewer than four checks? | “Tick all four checks. Nothing was recorded.” Research remains off. |
| What is the record? | The selected CLI and timestamp in local settings; it survives host restart and is cleared when the Tutti connection changes. |
| What does the check not guarantee? | Tutti Bot cannot verify the CLI's actual enforcement. Prompt text can still leave through a search query or URL; CLI limits are not an OS boundary. |

## Code / assets on screen
| File | What to show |
|---|---|
| `docs/issues/220-verify-containment-and-minimal-research-prompts-for-all-job-purposes.md` | Journey mapping and completed requirements. |
| `docs/detailed-designs/actions/contain-untrusted-content/README.md` and `tests.md` | Profile capability, research gate, test outcomes and documented limits. |
| `docs/adr/0017-research-limits.md` | CLI profile arguments and probe scope; it is proposed by an agent and records tested limitations. |
| `src/tutti-bot-web/projects/app/src/app/features/setup/profiles-step/profiles-step.html` | Setup labels, missing-profile guidance, Check again and Continue. |
| `src/tutti-bot-web/projects/app/src/app/features/settings/profile-panel/profile-panel.html` | Agent profiles panel, configuration disclosure and Record check button. |
| `src/tutti-bot-web/projects/app/src/app/features/settings/containment-dialog/containment-dialog.html` | Exact four checks, CLI selector, incomplete and failed messages. |
| `src/TuttiBot.Application/Engine/JobFactory.cs` | Exact required capability attached to each relevant job purpose. |
| `src/TuttiBot.Host/Features/Settings/ContainmentEndpoints.cs` and `src/TuttiBot.Application/Research/ContainmentRecord.cs` | Local API, validation, setting write and health change. |
| `src/TuttiBot.Application/Research/ResearchRunHandler.cs` and `src/TuttiBot.Application/Status/ProfileStatus.cs` | Research gate and reported state. |
| `tests/e2e/journeys/containment.spec.ts` and `tests/TuttiBot.Host.Tests/ContainmentTests.cs` | Synthetic UI recovery, restart persistence and research gating. |
| `containment-recorded.png` | Repository Playwright test-double state with synthetic CLI and date, center-cropped and resized to 1920 by 1080. |
| `docs/video/assets/port-of-spain.mp3` | Supplied original soca music bed. |

## Run sheet
See [run-sheet.md](run-sheet.md) for generated shot timings.

## Demo commands
The screen image was captured with the project Playwright journey and repository test double:

```powershell
npx --no-install playwright test --config=tools/video/capture.config.mjs --project=journeys containment.spec.ts
```

The film shows `node tools/probe-research-limits.mjs` but does not execute it. The owner can run it against a configured CLI and temporary test workspace as described in `docs/adr/0017-research-limits.md`. The film uses a synthetic, already-recorded result and does not claim a live containment result.

## Pitfalls
Use the exact profile names. Continue in Setup does not mean profiles were found. Missing capabilities leave jobs waiting rather than falling back. Record a pass only after testing the research profile itself inside Tutti; running the probe directly is not the entire in-Tutti check. A saved record reflects the owner's test at that time and is not proof that future CLI versions preserve the same behavior. Research prompts can still expose their text through search or addresses.

## References
- `docs/architecture.md`, sections 4 and 8.
- `docs/issues/220-verify-containment-and-minimal-research-prompts-for-all-job-purposes.md`.
- `docs/detailed-designs/actions/contain-untrusted-content/README.md` and `tests.md`.
- `docs/adr/0017-research-limits.md` and `docs/adr/0004-thinking-through-tutti-jobs.md`.
- `src/TuttiBot.Application/Engine/JobFactory.cs`.
- `src/TuttiBot.Application/Research/ContainmentRecord.cs` and `ResearchRunHandler.cs`.
- `src/TuttiBot.Host/Features/Setup/ProfileEndpoints.cs` and `Features/Settings/ContainmentEndpoints.cs`.
- `src/tutti-bot-web/projects/app/src/app/features/setup/profiles-step/profiles-step.html`.
- `src/tutti-bot-web/projects/app/src/app/features/settings/profile-panel/profile-panel.html` and `containment-dialog/containment-dialog.html`.
- `tests/e2e/journeys/containment.spec.ts` and `tests/TuttiBot.Host.Tests/ContainmentTests.cs`.
