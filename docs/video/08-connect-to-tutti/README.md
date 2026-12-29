# 08 · Connect to Tutti

> **Runtime:** about 2:48 · **Audience:** Tutti Bot owners · **Prerequisites:** Tutti Bot running locally and a Tutti client token created for it

**Video:** [08-connect-to-tutti.mp4](08-connect-to-tutti.mp4) · [Slides](slides.html) · **Audio:** [08-connect-to-tutti.mp3](08-connect-to-tutti.mp3) · **Transcript:** [script.md](script.md) · **Timed run sheet:** [run-sheet.md](run-sheet.md)

## Why this video exists
A bot cannot send work until its host has checked a Tutti client token. This walkthrough follows the owner’s click through the local API check, accepted storage and health signal, then shows what to do after a rejected token or an unavailable Tutti.

## Learning objectives
By the end, the viewer can:
- Create a Tutti client token and connect it in Setup.
- Recognize the exact success result and continue setup.
- Explain what the host checks, stores and publishes after success.
- Retry safely after a rejected token or stopped Tutti.
- State the workflow and schedule limit of the current client token.

## Key questions
| Question | What a strong answer includes |
|---|---|
| Where does the token come from? | Tutti → Clients & network → Clients → New client → Create token. Tutti shows it once. |
| What does Connect do? | POST `/api/settings/engine` checks `GET /api/client` with the supplied bearer token. |
| What is stored after success? | Token in the OS credential store; address and client name in local settings. |
| What happens after a 401? | Token field error, no save; correct the token and retry. |
| What if Tutti is stopped? | Nothing changes; start Tutti and retry Connect. |
| What is not available? | The client token cannot create workflows or schedules; the host manages schedules. |

## Code / assets on screen
| File | What to show |
|---|---|
| `docs/setup.md` | Client creation steps, address requirements and token storage. |
| `docs/issues/241-add-settings-replace-token-dialog.md` | Later recovery path in Settings for a rejected token. |
| `docs/detailed-designs/engine/send-jobs/README.md` | `GET /api/client`, credential and setting writes, and client API limits. |
| `docs/detailed-designs/engine/send-jobs/tests.md` | L2-027 accepted, rejected, certificate, retry and viewport scenarios. |
| `src/tutti-bot-web/projects/app/src/app/features/setup/connect-step/connect-step.html` | Exact labels and Connected result. |
| `src/TuttiBot.Host/Features/Setup/EngineSettingsEndpoints.cs` | Local endpoint and field-specific 401 response. |
| `src/TuttiBot.Application/Engine/EngineConnection.cs` | Check-before-store order and post-check gate, sender and health updates. |
| `src/TuttiBot.Infrastructure/Engine/TuttiEngineClient.cs` | Documented client API check and certificate behavior. |
| `tests/e2e/journeys/connect.spec.ts` | Synthetic success, invalid token and stopped Tutti retry. |
| `connected-screen.png` | Test-double success screen; client name and token are synthetic. |
| `docs/video/assets/port-of-spain.mp3` | Supplied original soca music bed. |

## Run sheet
See [run-sheet.md](run-sheet.md) for generated shot timings.

## Demo commands
The browser journey uses `TuttiBot.TestHost` and the repository’s Tutti double:

```powershell
npx --no-install playwright test --config=tools/video/capture.config.mjs --project=journeys connect.spec.ts
```

The test checks the accepted client name, a field-level 401 error, and retry after the double stops and starts. It uses only synthetic credentials and a temporary loopback service.

## Pitfalls
Tutti shows the client token once. A failed check does not store a new token. Plain HTTP is allowed only to loopback; HTTPS uses operating-system certificate trust. The successful check confirms Tutti knows the client; it does not complete setup or create a job. The current client token cannot create workflows or schedules.

## References
- `docs/architecture.md`, sections 4 and 8.
- `docs/setup.md`, “Connect to Tutti”.
- `docs/issues/241-add-settings-replace-token-dialog.md`.
- `docs/detailed-designs/engine/send-jobs/README.md` and `tests.md`.
- `src/TuttiBot.Host/Features/Setup/EngineSettingsEndpoints.cs`.
- `src/TuttiBot.Application/Engine/EngineConnection.cs`.
- `src/TuttiBot.Infrastructure/Engine/TuttiEngineClient.cs`.
- `tests/e2e/journeys/connect.spec.ts`.