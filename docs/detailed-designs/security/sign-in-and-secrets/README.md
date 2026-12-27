# Sign in to the local UI and keep secrets

## Overview

The UI and its API listen on loopback. Loopback alone does not stop another local user or a web page in the
owner's browser, so the UI needs a session and protection against cross-site requests. Tokens and passwords
live in Windows Credential Manager or the macOS Keychain.

**sign-in link** — single-use address, valid for 60 s, that starts a session

**CSRF token** — value the browser adds in a header, which another site cannot read

The test scenarios for every acceptance criterion are in [tests.md](tests.md).

## Description

**Listener.** Kestrel binds `127.0.0.1` and `[::1]` on the configured port only, with HTTP. `HostGuard` refuses
any `Host` other than `127.0.0.1:<port>`, `localhost:<port>` or `[::1]:<port>`, and any `Origin` that does not
match.

**Sign in.** `tutti-bot open` connects to a named pipe that only the current user can open
(`PipeOptions.CurrentUserOnly`), receives a link `http://127.0.0.1:<port>/api/auth/link?code=…` and opens it.
The code is 32 random bytes, kept only as a hash in memory, valid once for 60 s. The host sets
`tuttibot_session`, `HttpOnly`, `SameSite=Strict`, `Path=/`, and redirects to `/sign-in#token=…`. The UI keeps
the CSRF token in `localStorage` and removes the fragment. Sessions are stored hashed and end after 12 hours
without use.

**Every `/api` route**, reads and the event stream included, needs the cookie and `X-Tutti-Bot-Token`
([ADR 0021](../../../adr/0021-choices-the-detailed-designs-make.md)). The event stream is read with `fetch`, so
that it can send the header. The cookie has no `Secure` flag, because the address is loopback HTTP. The
callback and sidecar routes use their own signatures and secrets and accept no session.

**Headers** on every response: `Content-Security-Policy: default-src 'self'; script-src 'self'; style-src
'self'; img-src 'self' data:; connect-src 'self'; object-src 'none'; base-uri 'none'; frame-ancestors 'none';
form-action 'self'`, `X-Content-Type-Options: nosniff`, `Referrer-Policy: no-referrer`. The Angular build turns
off inline critical CSS. Components whose styles Angular injects get a per-response nonce in `style-src`.

**Secrets.** `ISecretStore` has `CredentialManagerStore` (`CredWrite`, `CredRead`) and `KeychainStore`
(Security framework), called through P/Invoke. Names are `TuttiBot/tutti-token`, `/smtp-password`,
`/callback-master` and `/whatsapp-state-key`. There is no file fallback: an unavailable store raises
`SecretStoreUnavailable`, the feature stops and the screen says why. No API returns a secret. A newer unsigned
build may make macOS ask again for Keychain access; the packaging does not sign binaries, so this is a known
limit.

`KeychainStore` refuses a locked keychain; the sidecar supervisor asks again every 10 s. Windows calls are untried.

## Requirements

| L2 ID | Refines (L1) | Requirement |
|-------|--------------|-------------|
| `L2-049` | `L1-012` | The UI, its API, callbacks and sidecar endpoints must listen on loopback only, and the UI must require a session and CSRF protection. |
| `L2-050` | `L1-012` | Tokens and passwords must live in Windows Credential Manager or the macOS Keychain. |

## Diagrams

### System context

Only the signed-in owner gets a session; other pages and devices get nothing.

![System context — Sign in to the local UI and keep secrets](diagrams/c4-context.png)

### Containers

The link travels from the host to the command over a user-only pipe.

![Containers — Sign in to the local UI and keep secrets](diagrams/c4-container.png)

### Components

Three middlewares run before any endpoint.

![Components — Sign in to the local UI and keep secrets](diagrams/c4-component.png)

### Class structure

Sessions hold hashes; secrets never leave the store interface into data.

![Class structure — Sign in to the local UI and keep secrets](diagrams/class-structure.png)

### Behaviour — sign in

A used or old link gives no session.

![Behaviour — sign in — Sign in to the local UI and keep secrets](diagrams/sequence-signin.png)

### Behaviour — guard a changing request

A forged request fails before the endpoint runs.

![Behaviour — guard a changing request — Sign in to the local UI and keep secrets](diagrams/sequence-guard.png)
