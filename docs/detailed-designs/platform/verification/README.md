# Test doubles, key tests and host performance

## Overview

No test may reach a live Tutti, WhatsApp or mail server, install a service or use a real credential. The
repository therefore holds a stand-in for each outside thing. This feature defines those doubles, the tests
the architecture names as most important, and the host's performance checks.

**test double** — small program or class that behaves as the real dependency does, with controls for faults

**test host** — executable in `tests/` that composes `TuttiBot.Host` with the doubles and a control endpoint

The test scenarios for every acceptance criterion are in [tests.md](tests.md).

## Description

| Double | Form | Controls |
| --- | --- | --- |
| Tutti | `tools/tests/doubles/tutti-double.mjs`, extended from the current stand-in; used by .NET, sidecar and browser tests | lose a reply, key expiry, waiting reasons, statuses, `reset`, callbacks, 401, 429, 502 |
| Agent | `tools/tests/doubles/fake-agent.mjs` and scripted answers in the Tutti double | obey a hostile page, return invalid JSON |
| Sidecar | `tests/fakes/fake-sidecar.mjs` speaking the sidecar protocol | inbound message, disconnect, silence, exit |
| Mail server | `tests/fakes/fake-smtp.mjs` with a test certificate | stall, no TLS, record messages |
| Embedding model | `FakeEmbeddingModel`: hashed words into 384 dimensions, deterministic | unavailable |
| Credential store | `InMemorySecretStore` | unavailable |
| Clock | `FakeTimeProvider` (.NET `TimeProvider`) | advance, time zone, clock change |

The Tutti double implements the routes, statuses, waiting reasons, key period, streams, callbacks and limits
of the client API at Tutti commit `c85fea32`; `docs/client-api` was unchanged at `bbe464b`. Contract tests
send each documented request and compare the answer with `tools/tests/client-api-contract.json`, which holds the
routes and schemas of that commit's `openapi.yaml`. A call outside the client API gets `403`, and stopping the
double then fails the .NET test that made it. A scripted answer is not checked against the draft's schema, so
that a test can see the host's own check.

`TuttiBot.TestHost` accepts `--data`, `--port 0` and the doubles' addresses, prints one JSON line with its
address and a sign-in link, and exposes `/test/clock`, `/test/faults` and `/test/wake` on a second loopback
port. The production host has no such route.

**Commands.** `npm test` runs, in order: the existing script and tool tests, the design checks, the library
tests, the app's `vitest` specs, `node --test` for the sidecar and installers, `dotnet test`, then
Playwright. Any failure fails the command. `npm ci` also restores the sidecar packages; `dotnet test` restores
NuGet packages from committed lock files.

**The six tests of architecture section 11** carry the trait `Category=KeyTest`, and each of the six rows of
section 10 has one test with `Category=FailureRow`. An architecture test reads each acceptance test's first
comment and fails one without `// Traces to: L2-nnn`.

**Performance.** `tests/TuttiBot.Performance` seeds 20 bots with 10,000 memories each in a temporary
database and measures the targets of [ADR 0011](../../../adr/0011-schedules-limits-and-performance.md). It
runs on demand (`npm run test:performance`) and not in `npm test`, because shared computers give unstable
times. A release run on the reference computer of 8 GB and 4 cores is required; none has been made.

## Requirements

| L2 ID | Refines (L1) | Requirement |
|-------|--------------|-------------|
| `L2-068` | `L1-016` | The host must meet the targets of ADR 0011 with 20 bots and 10,000 memories per bot on the reference computer. |
| `L2-071` | `L1-017` | The repository must provide a Tutti test double, a fake sidecar, a fake mail server, a fake embedding model, a fake credential store and a controllable clock. |
| `L2-072` | `L1-017` | The six tests of section 11 of the architecture and one test for each row of its failure table must exist and run with `npm test`. |

## Diagrams

### System context

Tests stand where the owner and the outside systems stand.

![System context — Test doubles, key tests and host performance](diagrams/c4-context.png)

### Containers

The test host replaces outside adapters and keeps every other part real.

![Containers — Test doubles, key tests and host performance](diagrams/c4-container.png)

### Components

Each interface of the application layer has one test implementation.

![Components — Test doubles, key tests and host performance](diagrams/c4-component.png)

### Class structure

The doubles implement the same interfaces as the production adapters.

![Class structure — Test doubles, key tests and host performance](diagrams/class-structure.png)

### Behaviour — run one acceptance test

Each test owns its folder, ports and processes, so two runs do not meet.

![Behaviour — run one acceptance test — Test doubles, key tests and host performance](diagrams/sequence-run.png)
