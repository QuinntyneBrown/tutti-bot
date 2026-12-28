# Create each Tutti job once

## Overview

Long work, including a bot's thinking, runs as jobs in Tutti. The host is a client of Tutti's documented
client API ([ADR 0003](../../../adr/0003-engine-through-client-api.md)). It signs in with a client token made
for Tutti Bot and creates every job with `POST /api/jobs`.

**engine request** — saved record of one job the host intends to create, holding its ID, exact body and state

**idempotency key** — value in the `Idempotency-Key` header that makes Tutti return the first job again for
the same body, for 24 hours

**unknown send** — create request whose answer never arrived, so the host cannot tell whether a job exists

The test scenarios for every acceptance criterion are in [tests.md](tests.md).

## Description

**Interface.** `IEngineClient` in `TuttiBot.Application` is the only way to the engine. `TuttiEngineClient`
in Infrastructure implements it over `HttpClient`.

| Method | Route |
| --- | --- |
| `GetClientAsync` | `GET /api/client` |
| `CreateJobAsync(body, key)` | `POST /api/jobs` |
| `FindJobsAsync(q)` | `GET /api/jobs?q=…&limit=200` |
| `GetJobAsync(id)` | `GET /api/jobs/{id}` |
| `CancelJobAsync(id)` | `POST /api/jobs/{id}/cancel` |
| `FollowAsync(id, lastEventId)` | `GET /api/jobs/{id}/events` |
| `ListActiveAsync` | `GET /api/jobs?status=active&limit=200` |

The client sends `Authorization: Bearer` with the token from `ISecretStore`. It uses the operating system's
certificate trust and has no option to skip validation. It maps `401` to `TokenRejected`, `429` to a wait of
`Retry-After`, `502`, `503` and connection failures to `Unavailable`, and other problem details to
`Refused` with Tutti's title.

**Building a job.** `JobFactory` makes the draft. Only the fields below are ever set, since Tutti refuses
others.

| Field | Value |
| --- | --- |
| `kind` | `custom` |
| `title` | `tutti-bot <purpose> <request ID>`, at most 200 characters |
| `prompt` | at most 24,000 characters for model jobs (ADR 0015), and always within Tutti's 65,536 |
| `output` | `{ "format": "json", "schema": … }` for structured purposes; the host validates the result again |
| `timeLimitSeconds` | 300 for thinking, extraction, comparison and minutes; 1,800 otherwise, settable 60 to 14,400 |
| `requiredCapabilities` | `agent:tutti-bot-think` or `agent:tutti-bot-research` for model jobs |
| `priority` | `high` for work a chat message raised, `normal` otherwise |
| `localOnly` | `true`; only a research request whose prompt holds no personal field may set `false`, and no MVP path does |
| `dependsOn` | job IDs of earlier requests in the same ordered group |
| `callback` | `{ url: "http://127.0.0.1:<port>/callbacks/tutti/<request ID>", secret }` |
| `dedupKey` | the request ID |
| `maxAttempts` | 1 for model jobs and unrestricted jobs, else omitted ([ADR 0021](../../../adr/0021-choices-the-detailed-designs-make.md)) |

A job that depends on a local job is local. A body over 128 KiB, or a prompt over budget after
`ContextBuilder` has trimmed it, becomes `Refused`, and the owner is told.

A job that needs earlier results is not saved with a prompt until those jobs succeed; `RequestPlanner` then
writes the prompt with their outputs, marked as data.

**Saving before sending.** The request row holds the key and the serialized draft with a placeholder for the
callback secret. The sender puts in `HMAC-SHA256(master secret, request ID)` in hexadecimal. The
serialization is deterministic, so a retry sends the same bytes and no secret is stored.

Once a model request has ended and its result is applied, the host clears its body and result, which can hold
memories, and keeps the IDs and states.

**Sending.** `EngineSender` is an outbox worker.

| State | Meaning | Next |
| --- | --- | --- |
| `Saved` | never sent | mark `Sending`, call `CreateJobAsync` |
| `Sending` or `Unknown`, first sent under 23 h ago | answer lost | send the same key and body |
| `Unknown`, older | key may have expired | `FindJobsAsync(request ID)`; adopt a match, else send |
| `Unknown`, over 7 days, no match | a finished job may have left the list | ask the owner |
| `Accepted` | job ID saved | follow |

If the job list cannot be read, nothing is sent. The one hour margin below the 24 hour period covers clock
differences.

**Tutti stopped.** On `Unavailable` the request stays `Saved` or `Unknown`. `NextTryAt` doubles from 5 s to
5 minutes. `EngineStatusSource`, the `OutageTracker` of the diagrams, shows one banner while an outage holds work up, and it goes at the first success.

**Settings.** `POST /api/settings/engine` takes the address and token and calls `GET /api/client` with
them. Only when Tutti knows the client does it store the token in the credential store and the address in the
database; the screen shows the returned client name. Without a token it uses the stored one, and only for the
address that one was checked with.

## Requirements

| L2 ID | Refines (L1) | Requirement |
|-------|--------------|-------------|
| `L2-027` | `L1-008` | The host must sign in to Tutti with a client token created for Tutti Bot, held in the credential store, through `IEngineClient` and the documented client API only. |
| `L2-028` | `L1-008` | The host must create each job with `POST /api/jobs` with the fields the architecture names. |
| `L2-029` | `L1-008` | A retry must never create a second job, also after Tutti's 24-hour key period. |
| `L2-058` | `L1-014` | When Tutti is stopped, the host must keep the action, tell the owner and retry with the same key. |

## Diagrams

### System context

Tutti is the only engine, and the owner supplies the token Tutti made.

![System context — Create each Tutti job once](diagrams/c4-context.png)

### Containers

The host saves each request in the database before the network call.

![Containers — Create each Tutti job once](diagrams/c4-container.png)

### Components

A factory builds the draft once; the sender only replays it.

![Components — Create each Tutti job once](diagrams/c4-component.png)

### Class structure

An `EngineRequest` carries everything a retry needs.

![Class structure — Create each Tutti job once](diagrams/class-structure.png)

### Behaviour — create a job after a lost reply

The key protects a repeat inside 24 hours, and the title search protects a later one.

![Behaviour — create a job after a lost reply — Create each Tutti job once](diagrams/sequence-create.png)

### Behaviour — Tutti is stopped

The action is kept, the owner hears once, and the same request is retried.

![Behaviour — Tutti is stopped — Create each Tutti job once](diagrams/sequence-outage.png)
