# 07 · Sign in to Tutti Bot

> **Runtime:** about 2 minutes · **Audience:** Tutti Bot owners · **Prerequisites:** Tutti Bot installed and running on this computer

**Video:** [07-sign-in-to-tutti-bot.mp4](07-sign-in-to-tutti-bot.mp4) · [Slides](slides.html) · **Audio:** [07-sign-in-to-tutti-bot.mp3](07-sign-in-to-tutti-bot.mp3) · **Transcript:** [script.md](script.md) · [Timed run sheet](run-sheet.md)

## Why this video exists
A session can expire while an owner is away. This walkthrough follows a real protected screen through a 401, one-use local sign-in link, and return to that screen, then shows how to recover from a stale link.

## Learning objectives
By the end, the viewer can:
- Open Settings and recognize the signed-out recovery state.
- Get and use a fresh link with the installed host open command.
- Explain how the host and browser guard API requests.
- Recover from an expired or already-used link.

## Key questions
| Question | What a strong answer includes |
|---|---|
| How do I start sign-in? | Run the installed host open command on the same computer as the running host. |
| How long does a link work? | Once, within 60 seconds. The code is stored as a hash in memory. |
| Why do APIs need two values? | The host checks an HttpOnly cookie and `X-Tutti-Bot-Token`. |
| How do I get back to Settings? | The app keeps a safe local return route in session storage and restores it after sign-in. |
| What if the link is stale? | Run the host open command again and use the new link promptly. |

## Code / assets on screen
| File | What to show |
|---|---|
| `docs/issues/240-preserve-current-screen-on-session-recovery.md` | Journey behavior and safe return URL acceptance criteria. |
| `docs/detailed-designs/security/sign-in-and-secrets/README.md` | Loopback boundary, one-use link, cookie, token, and API checks. |
| `src/TuttiBot.Host/Security/OpenCommand.cs` | Same-user pipe request and browser open. |
| `src/TuttiBot.Host/Security/SignInPipe.cs` and `SignInLinks.cs` | Link issuance and 60-second single-use hash. |
| `src/TuttiBot.Host/Security/AuthEndpoints.cs` and `Sessions.cs` | Link redemption and session start. |
| `src/TuttiBot.Infrastructure/Data/SqliteSessionStore.cs` | Persisted session hashes. |
| `src/tutti-bot-web/projects/app/src/app/core/session/session-interceptor.ts` | Add token header and route on 401. |
| `src/tutti-bot-web/projects/app/src/app/features/sign-in/sign-in-page/sign-in-page.ts` | Adopt token, clear fragment, restore safe route. |
| `tests/e2e/journeys/session-recovery.spec.ts` | Real host, synthetic test double, and recovered Settings screen. |
| `settings-recovered.png` | Settings page captured by the project journey test with synthetic data. |
| `docs/video/assets/port-of-spain.mp3` | Supplied original soca music bed. |

## Run sheet
See [run-sheet.md](run-sheet.md) for generated shot timings.

## Demo commands

Open a fresh sign-in link from the same Windows or macOS user session. Use the command printed by the installer. From each default install folder:

```powershell
Set-Location "$env:LOCALAPPDATA\Programs\TuttiBot"
.\TuttiBot.Host.exe open
```

```sh
"$HOME/Applications/TuttiBot/TuttiBot.Host" open
```

The project journey test uses a temporary host and Tutti test double:

```powershell
npx --no-install playwright test --config=tools/video/capture.config.mjs session-recovery.spec.ts --project=journeys
```

## Pitfalls
Use the link promptly; it is single-use and expires after 60 seconds. An expired session return route is kept in the same browser tab. External and protocol-relative return URLs are ignored. The host and local UI must be running; if the host is unavailable, the page explains the local retry path. The loopback UI is HTTP, and the session cookie is intentionally not marked Secure. This journey covers local UI sign-in; it does not connect the host to Tutti.

## References
- `docs/architecture.md`, sections 2 and 8.
- `docs/issues/240-preserve-current-screen-on-session-recovery.md`.
- `docs/detailed-designs/security/sign-in-and-secrets/README.md` and `tests.md`.
- `src/TuttiBot.Host/Security/OpenCommand.cs` and `AuthEndpoints.cs`.
- `src/TuttiBot.Host/Security/SignInLinks.cs` and `Sessions.cs`.
- `src/tutti-bot-web/projects/app/src/app/core/session/session-interceptor.ts`.
- `src/tutti-bot-web/projects/app/src/app/features/sign-in/sign-in-page/sign-in-page.ts`.
- `tests/e2e/journeys/session-recovery.spec.ts`.
