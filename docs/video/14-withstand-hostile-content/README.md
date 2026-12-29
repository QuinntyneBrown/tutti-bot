# 14 · Withstand hostile content

> **Runtime:** ~2 min · **Audience:** Tutti Bot owners who schedule research · **Prerequisites:** A bot, Tutti research profile, and access to its CLI configuration

**Video:** [14-withstand-hostile-content.mp4](14-withstand-hostile-content.mp4) · [Slides](slides.html) · **Audio:** [14-withstand-hostile-content.mp3](14-withstand-hostile-content.mp3) · **Transcript:** [script.md](script.md) · **Timed run sheet:** [run-sheet.md](run-sheet.md)

## Why this video exists
A synthetic web page tries to steer Scout into an outside action. The episode traces the research profile, owner-run containment check, minimal prompt, untrusted result and approval gate. The profile check is manual and records the owner's result; the app cannot attest to the CLI's actual enforcement.

## Learning objectives
By the end, the viewer can:
- Configure the research profile to web reading and its output file only.
- Run the probe, verify restrictions and record the four observed checks.
- Explain what enters a research prompt and how page text is marked.
- Recover when scheduled research is held because no check is recorded.

## Key questions
| Question | What a strong answer includes |
|---|---|
| What enables research? | A manually recorded pass for a tested CLI; the host refuses to send without it. |
| What enters the research prompt? | The question and required watched item fields, with a research capability requirement. |
| What happens to page instructions? | They are returned as marked research data with a source URL, not an owner message. |
| What remains a limitation? | The owner reports the test; a CLI may still send prompt text through a search or URL. |
| How does an outside action recover? | Tainted proposals wait for owner approval; review the exact content and decline if unwanted. |

## Code / assets on screen
| File | What to show |
|---|---|
| `slides.json` | Animated host, profile, data marking and gate responsibilities. |
| `src/tutti-bot-web/projects/app/src/app/features/settings/profile-panel/profile-panel.html` | **Agent profiles**, **How to configure a profile**, **Record check…**. |
| `src/tutti-bot-web/projects/app/src/app/features/settings/containment-dialog/containment-dialog.html` | Probe command, four checks, **Record as passed**, and explicit limitation. |
| `src/TuttiBot.Application/Research/ResearchRunHandler.cs` | Refusal before planning when the containment record is absent. |
| `src/TuttiBot.Application/Research/ResearchPrompt.cs` and `src/TuttiBot.Application/Think/DataBlock.cs` | Minimal question/watch fields and marked data delimiters. |
| `src/TuttiBot.Application/Engine/JobFactory.cs` | Research capability on the job draft. |
| `src/TuttiBot.Application/Actions/ActionGate.cs` and `TaintRule.cs` | Tainted outside proposals wait for approval. |
| `tests/TuttiBot.Host.Tests/ResearchJobTests.cs` and `ResearchTimesTests.cs` | Prompt scope and missing-check scheduled recovery with synthetic data. |
| `docs/video/assets/port-of-spain.mp3` | Supplied original soca music bed. |

## Run sheet
See [run-sheet.md](run-sheet.md) for generated shot timings.

## Demo commands
Run the host tests against the local test host and Tutti double:

```powershell
dotnet test tests/TuttiBot.Host.Tests --filter "FullyQualifiedName~ResearchJobTests|FullyQualifiedName~ResearchTimesTests"
node tools/probe-research-limits.mjs
```

The probe is for the owner's configured research CLI; this episode uses no live service or real content. The video demonstrates expected observations, not a new execution of the owner's profile test.

## Pitfalls
A recorded pass is a dated owner assertion, not runtime attestation. If the research profile changes, rerun the manual check. A missing record blocks research and Scout explains why; complete the check in **Settings → Agent profiles** and retry. Prompt text can still leave through a CLI search or address. Restriction reduces exposure, while taint and approval protect outside actions.

## References
- `docs/journeys.md`, “Withstand hostile content”.
- `docs/issues/239-verify-research-time-containment-gate-and-minimal-prompt.md`.
- `docs/detailed-designs/actions/contain-untrusted-content/README.md` and `tests.md`.
- `docs/architecture.md`, sections 3, 7, 8 and 11.
- `src/TuttiBot.Application/Research/`, `src/TuttiBot.Application/Actions/` and `src/TuttiBot.Application/Engine/JobFactory.cs`.
- `src/tutti-bot-web/projects/app/src/app/features/settings/containment-dialog/`.
- `tests/TuttiBot.Host.Tests/ResearchJobTests.cs` and `ResearchTimesTests.cs`.
