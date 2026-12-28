# Carry out actions and never repeat an unclear one

## Overview

Jobs gather and prepare. The host alone sends, signs up and spends, because it alone holds the credentials.
An outside action is attempted at most once, since a timeout does not say whether it happened.

**outcome unclear** — mark on a Failed action whose effect may or may not have happened

The test scenarios for every acceptance criterion are in [tests.md](tests.md).

## Description

**Handlers**, one class each in `TuttiBot.Application`:

| Handler | Work |
| --- | --- |
| `MessageOwnerHandler` | saves a reply or notice and routes it |
| `ResearchRunHandler` | saves a research engine request with the question and watch fields only; its schema is `{ summary, findings: [{ text, url, price?: { amount, currency, watchItemId } }] }` |
| `PhotosEditHandler` | copies the files, records originals' hashes, saves a job on an unrestricted agent |
| `GeneralJobHandler` | saves a `custom` job that is told to only gather or prepare |
| `EmailSendHandler` | sends through `IMailSender` with an `outside_attempts` row |
| `UnavailableHandler` | `money.spend` and `account.signup`: Failed, "nothing can carry this out" |
| record, goal and watchlist handlers | database changes in the gate's transaction |

A job action stays `Running` until its job ends, then becomes `Done` or `Failed`.

**Resuming.** A handler that only changes the database commits its change and the action's new state in one
transaction. `engine_requests` is unique on `(action_id, attempt)` and `messages` on `action_id`, so a resumed
handler finds the request or reply it already made, and the one retry of an invalid answer is still possible.

**Photo edits.** Files are limited to the bot's watched folders. The handler copies them to
`jobs/<request ID>/in`, and the prompt names that folder and `…/out`, with no credential. When the job ends,
`OriginalsCheck` compares each original's SHA-256 with the saved one, reports any change to the owner and
lists the new files in `out`.

**Outside sends.** `OutsideAction.Run` commits an `outside_attempts` row, calls the effect once with a time
limit of 60 s, then commits the result. A timeout, a lost connection after the message was handed over, or a
restart with an open row gives `Failed` with outcome unclear. An error before anything was handed over, such
as a refused connection, gives `Failed` with its reason. Neither is retried by the host.

A stop before anything was handed over takes the attempt back, and the next start makes it (proposed by an agent).

**Try again.** `POST /api/actions/{id}/retry` creates a new action with the same values and always
a new approval request, even if the bot's override says run. It answers with that request. A second call for the same action finds it by `actions.retry_of` and makes no other.

## Requirements

| L2 ID | Refines (L1) | Requirement |
|-------|--------------|-------------|
| `L2-038` | `L1-009` | If the outcome of an outside action is unclear, the host must not repeat it automatically. |
| `L2-039` | `L1-009` | Jobs must only gather or prepare; sending, signing up and spending must belong to the host, which alone holds the credentials. |

## Diagrams

### System context

Only the host touches the mail server; Tutti jobs receive no credential.

![System context — Carry out actions and never repeat an unclear one](diagrams/c4-context.png)

### Containers

Secrets stay between the host and the credential store.

![Containers — Carry out actions and never repeat an unclear one](diagrams/c4-container.png)

### Components

Every outside effect passes through one wrapper that records the attempt.

![Components — Carry out actions and never repeat an unclear one](diagrams/c4-component.png)

### Class structure

Handlers share one contract and return one of three outcomes.

![Class structure — Carry out actions and never repeat an unclear one](diagrams/class-structure.png)

### Behaviour — send an approved email

The attempt is recorded first, so a crash or timeout never leads to a second send.

![Behaviour — send an approved email — Carry out actions and never repeat an unclear one](diagrams/sequence-send.png)

### Behaviour — edit photos on copies

The job sees copies, and the originals are compared afterwards.

![Behaviour — edit photos on copies — Carry out actions and never repeat an unclear one](diagrams/sequence-photo.png)
