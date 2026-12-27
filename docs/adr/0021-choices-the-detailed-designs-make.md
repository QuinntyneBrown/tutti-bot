# ADR 0021: Choices the detailed designs make

**Status:** Proposed by an agent. The owner has not accepted it.
**Date:** 2026-12-27

## Context

The detailed designs in `docs/detailed-designs/` had to settle points that the architecture, the
requirements and the earlier records leave open. None changes the architecture.

## Decision

| # | Choice | Reason |
| --- | --- | --- |
| 1 | Every UI API route, reads included, needs the session cookie **and** the CSRF token in a header. The token is given once, in the fragment of the address after sign-in, and kept in `localStorage`. | A browser sends a loopback cookie to every port of that address. The token is held per origin, port included, so a copied cookie alone reads nothing. |
| 2 | The installed command `tutti-bot open` asks the running host for a sign-in link over a named pipe that only the current user can open. | The link then needs no network route that another local program could call. |
| 3 | The host starts the sidecar and writes one line to its standard input: a secret for this run, the WhatsApp state key and addresses. The sidecar exits when that input closes. | No secret appears on a command line, in the environment or on disk. No sidecar outlives the host. |
| 4 | A delivery or other outside send that was in flight at a crash is marked unclear and not sent again. | Section 7 forbids an automatic repeat when the outcome is unclear. |
| 5 | Jobs that call a model and jobs on an unrestricted agent are sent with `maxAttempts` 1. Other jobs keep Tutti's default. | A rerun after a lost computer would exceed the daily limit, or repeat an unrestricted agent's work. |
| 6 | Within Tutti's key period an unknown send is repeated with the same key and body. The search by job title comes first only for older sends. This narrows ADR 0006 to what L2-029 asks. | The key already prevents a second job inside that period. |
| 7 | The host turns `(at)` back into `@` only in the typed recipient field of `email.send`, before validation. The approval shows the final address. | [ADR 0017](0017-research-limits.md) replaces `@` in prompts, so a model reads addresses that way. |
| 8 | A release package holds the self-contained host, the built UI, the sidecar with its packages and the embedding model. The computer needs Tutti and Node 22 or later. | The installer then builds and downloads nothing. |
| 9 | The WhatsApp account that is linked may be a second account or the owner's own, in which case only the chat with their own number is heard. The owner chooses. | The architecture names the owner's number and no account. |
| 10 | Email is sent with `MailKit` (MIT, 5.2.0 on 2026-12-27). WhatsApp uses `baileys` (MIT, 7.3.1). | Both licences allow this use. .NET's `SmtpClient` is not recommended by its own documentation. |
| 11 | macOS uses the file keychain and refuses a locked one. | The newer one needs signing. A dialog would hold up the host. |
| 12 | Windows credentials are not roamed. | A local Tutti token is useless elsewhere. |

## Consequences

A UI tab opened on a computer whose `localStorage` was cleared needs a new sign-in link. An unclear delivery
is shown to the owner, who can send the message again.
