# Detailed designs

These designs refine [the architecture](../architecture.md), which wins over them, the
[requirements](../specs/L2.md) and the [decision records](../adr/README.md), which are proposed by an agent.
Nothing described here is built. The designs cover all 75 detailed requirements and their 363
acceptance criteria.

## Components

The solution layout is that of architecture section 2.

![Containers of Tutti Bot](diagrams/containers.png)

| Component | Responsibility | Designed mainly in |
| --- | --- | --- |
| `TuttiBot.Domain` | entities, state rules, limits | [bots](bots/manage-bots/README.md), [actions](actions/gate-and-approve/README.md), [memory](memory/remember/README.md) |
| `TuttiBot.Application` | use cases, interfaces, the section 2 components | every feature |
| `TuttiBot.Infrastructure` | SQLite, Tutti client, SMTP, files, embeddings, credential stores, sidecar process | [data store](platform/data-store/README.md), [engine](engine/send-jobs/README.md), [sign-in](security/sign-in-and-secrets/README.md) |
| `TuttiBot.Host` | hosted services, loopback API, static UI, commands | [sign-in](security/sign-in-and-secrets/README.md), [installation](platform/install-and-start/README.md), [recovery](platform/recovery/README.md) |
| `tutti-bot-web` | Angular UI on Tutti's design system | [web application](web/application-shell/README.md) |
| `whatsapp-sidecar` | passes messages to and from WhatsApp | [WhatsApp](channels/whatsapp/README.md) |

## Host components of architecture section 2

| Component | Project | Design |
| --- | --- | --- |
| HeartbeatService | Host | [detect changes](wake-cycle/detect-changes/README.md) |
| EventWatchers | Host, Infrastructure | [detect changes](wake-cycle/detect-changes/README.md), [follow jobs](engine/follow-jobs/README.md) |
| WakeQueue | Application | [run wake-ups](wake-cycle/run-wake-ups/README.md) |
| BotRunner | Host | [run wake-ups](wake-cycle/run-wake-ups/README.md) |
| ContextBuilder | Application | [think](wake-cycle/think/README.md) |
| Thinker | Application | [think](wake-cycle/think/README.md) |
| ActionGate | Application | [gate and approve](actions/gate-and-approve/README.md) |
| EngineClient (`IEngineClient`) | Application interface, Infrastructure | [send jobs](engine/send-jobs/README.md) |
| MemoryService | Application | [remember](memory/remember/README.md), [recall and manage](memory/recall-and-manage/README.md) |
| ChannelRouter | Application | [route and email](channels/route-and-email/README.md) |

## Features

| Area | Design | Requirements | Scenarios |
| --- | --- | --- | --- |
| Data, installation, recovery and verification | [Keep data, lay out the solution and report health](platform/data-store/README.md) | L2-073, L2-074, L2-075 | [tests](platform/data-store/tests.md) |
| Data, installation, recovery and verification | [Install on Windows and macOS and start at sign-in](platform/install-and-start/README.md) | L2-055, L2-056, L2-057 | [tests](platform/install-and-start/tests.md) |
| Data, installation, recovery and verification | [Recover at every stage without loss or repeat](platform/recovery/README.md) | L2-061, L2-062 | [tests](platform/recovery/tests.md) |
| Data, installation, recovery and verification | [Test doubles, key tests and host performance](platform/verification/README.md) | L2-068, L2-071, L2-072 | [tests](platform/verification/tests.md) |
| Bots and goals | [Manage bots, their instructions and goals](bots/manage-bots/README.md) | L2-001, L2-002, L2-003 | [tests](bots/manage-bots/tests.md) |
| Checks, wake queue, limits and thinking | [Detect changes and research times](wake-cycle/detect-changes/README.md) | L2-004, L2-005, L2-006, L2-008 | [tests](wake-cycle/detect-changes/tests.md) |
| Checks, wake queue, limits and thinking | [Run wake-ups one at a time, within limits](wake-cycle/run-wake-ups/README.md) | L2-007, L2-011, L2-012 | [tests](wake-cycle/run-wake-ups/tests.md) |
| Checks, wake queue, limits and thinking | [Build the prompt and take one thinking step](wake-cycle/think/README.md) | L2-009, L2-010 | [tests](wake-cycle/think/tests.md) |
| Conversation | [Chat with a bot and ask how work is going](chat/chat-with-a-bot/README.md) | L2-013, L2-014, L2-070 | [tests](chat/chat-with-a-bot/tests.md) |
| Memory | [Save messages and turn them into memories](memory/remember/README.md) | L2-015, L2-016, L2-017, L2-018, L2-064 | [tests](memory/remember/tests.md) |
| Memory | [Recall, view, correct and delete memories](memory/recall-and-manage/README.md) | L2-019, L2-020, L2-021, L2-022 | [tests](memory/recall-and-manage/tests.md) |
| Shared records, meetings, watchlists | [Keep shared contacts, entities and life events](records/shared-records/README.md) | L2-023, L2-024 | [tests](records/shared-records/tests.md) |
| Shared records, meetings, watchlists | [Hold meetings between bots and keep minutes](records/meetings/README.md) | L2-025 | [tests](records/meetings/tests.md) |
| Shared records, meetings, watchlists | [Watch items and recheck them when due](records/watchlists/README.md) | L2-026 | [tests](records/watchlists/tests.md) |
| Tutti client | [Create each Tutti job once](engine/send-jobs/README.md) | L2-027, L2-028, L2-029, L2-058 | [tests](engine/send-jobs/tests.md) |
| Tutti client | [Follow jobs, accept callbacks and report engine failures](engine/follow-jobs/README.md) | L2-030, L2-031, L2-032, L2-059, L2-060 | [tests](engine/follow-jobs/tests.md) |
| Gate, approvals, handlers and containment | [Gate actions, approve exact content and log them](actions/gate-and-approve/README.md) | L2-033, L2-034, L2-035, L2-036, L2-037, L2-040 | [tests](actions/gate-and-approve/tests.md) |
| Gate, approvals, handlers and containment | [Carry out actions and never repeat an unclear one](actions/execute-actions/README.md) | L2-038, L2-039 | [tests](actions/execute-actions/tests.md) |
| Gate, approvals, handlers and containment | [Contain untrusted content](actions/contain-untrusted-content/README.md) | L2-051, L2-052, L2-053, L2-054 | [tests](actions/contain-untrusted-content/tests.md) |
| UI, WhatsApp and email delivery | [Deliver messages and notices, and send email](channels/route-and-email/README.md) | L2-045, L2-048, L2-063 | [tests](channels/route-and-email/tests.md) |
| UI, WhatsApp and email delivery | [Pass WhatsApp messages through the sidecar and accept codes](channels/whatsapp/README.md) | L2-046, L2-047 | [tests](channels/whatsapp/tests.md) |
| Sign-in and secrets | [Sign in to the local UI and keep secrets](security/sign-in-and-secrets/README.md) | L2-049, L2-050 | [tests](security/sign-in-and-secrets/tests.md) |
| Angular application | [Build the web application on the design system](web/application-shell/README.md) | L2-041, L2-042, L2-043, L2-044, L2-065, L2-066, L2-067, L2-069 | [tests](web/application-shell/tests.md) |

Test levels and the shared viewport check are in [testing.md](testing.md). Journeys across screens, with page
objects and test data, are in [browser-journeys.md](browser-journeys.md).

## Build order

The order follows [ADR 0009](../adr/0009-mvp-scope.md): the largest risk first, and the approval gate before any
outside action exists.

![Build order between components](diagrams/build-order.png)

| Step | Delivers | Needs | Done when |
| --- | --- | --- | --- |
| 0 | Thinking-delay measurement | exists: `tools/measure-thinking.mjs` | the owner has run it against a real Tutti; still open |
| 1 | `TuttiBot.Domain` | nothing | state rules pass unit tests |
| 2 | Application interfaces | 1 | the architecture test for dependencies passes |
| 3 | Tutti double extended, fakes, test host | 2 | contract tests pass |
| 4 | Store and migrations, engine client, secrets | 2, 3 | `L2-027` to `L2-031` and `L2-074` pass |
| 5 | Host: sign-in, wake queue, heartbeat, thinking, chat API, recovery skeleton | 4 | a message produces a reply against the double |
| 6 | Web shell, sign-in, setup, bots, chat | 5 | journeys J1 and J2 pass |
| 7 | Action gate, approvals, log, policy | 6 | the key test for approvals passes; J3 and J4 pass |
| 8 | Memory | 7, model files | J5 passes |
| 9 | Shared records, meetings, watchlists | 8 | J7 and J8 pass |
| 10 | Research and containment | 9, the owner's profiles | J6 passes |
| 11 | Email, then the WhatsApp sidecar | 7 | J9 passes |
| 12 | Installers and release package | 10, 11 | dry runs and temporary-folder installs pass |

Steps 8 to 10 and step 11 are independent after step 7. Recovery is not a late step: each step adds its crash
points and keeps the restart test passing.

## Traceability

Each detailed requirement is designed in one feature, which lists it in its Requirements table with its level 1
parent. Each criterion has one scenario in that feature's `tests.md`. `npm run check:designs` checks both.

| L2 ID | Refines (L1) | Feature | Criteria |
| --- | --- | --- | --- |
| `L2-001` | `L1-001` | [bots/manage-bots](bots/manage-bots/README.md) | 5 |
| `L2-002` | `L1-001` | [bots/manage-bots](bots/manage-bots/README.md) | 4 |
| `L2-003` | `L1-001` | [bots/manage-bots](bots/manage-bots/README.md) | 6 |
| `L2-004` | `L1-002` | [wake-cycle/detect-changes](wake-cycle/detect-changes/README.md) | 4 |
| `L2-005` | `L1-002` | [wake-cycle/detect-changes](wake-cycle/detect-changes/README.md) | 4 |
| `L2-006` | `L1-002` | [wake-cycle/detect-changes](wake-cycle/detect-changes/README.md) | 4 |
| `L2-007` | `L1-002` | [wake-cycle/run-wake-ups](wake-cycle/run-wake-ups/README.md) | 4 |
| `L2-008` | `L1-002` | [wake-cycle/detect-changes](wake-cycle/detect-changes/README.md) | 5 |
| `L2-009` | `L1-003` | [wake-cycle/think](wake-cycle/think/README.md) | 7 |
| `L2-010` | `L1-003` | [wake-cycle/think](wake-cycle/think/README.md) | 4 |
| `L2-011` | `L1-003` | [wake-cycle/run-wake-ups](wake-cycle/run-wake-ups/README.md) | 4 |
| `L2-012` | `L1-003` | [wake-cycle/run-wake-ups](wake-cycle/run-wake-ups/README.md) | 5 |
| `L2-013` | `L1-004` | [chat/chat-with-a-bot](chat/chat-with-a-bot/README.md) | 8 |
| `L2-014` | `L1-004` | [chat/chat-with-a-bot](chat/chat-with-a-bot/README.md) | 5 |
| `L2-015` | `L1-005` | [memory/remember](memory/remember/README.md) | 2 |
| `L2-016` | `L1-005` | [memory/remember](memory/remember/README.md) | 7 |
| `L2-017` | `L1-005` | [memory/remember](memory/remember/README.md) | 5 |
| `L2-018` | `L1-005` | [memory/remember](memory/remember/README.md) | 3 |
| `L2-019` | `L1-005` | [memory/recall-and-manage](memory/recall-and-manage/README.md) | 3 |
| `L2-020` | `L1-005` | [memory/recall-and-manage](memory/recall-and-manage/README.md) | 4 |
| `L2-021` | `L1-005` | [memory/recall-and-manage](memory/recall-and-manage/README.md) | 5 |
| `L2-022` | `L1-005` | [memory/recall-and-manage](memory/recall-and-manage/README.md) | 5 |
| `L2-023` | `L1-006` | [records/shared-records](records/shared-records/README.md) | 7 |
| `L2-024` | `L1-006` | [records/shared-records](records/shared-records/README.md) | 5 |
| `L2-025` | `L1-006` | [records/meetings](records/meetings/README.md) | 9 |
| `L2-026` | `L1-007` | [records/watchlists](records/watchlists/README.md) | 6 |
| `L2-027` | `L1-008` | [engine/send-jobs](engine/send-jobs/README.md) | 6 |
| `L2-028` | `L1-008` | [engine/send-jobs](engine/send-jobs/README.md) | 8 |
| `L2-029` | `L1-008` | [engine/send-jobs](engine/send-jobs/README.md) | 4 |
| `L2-030` | `L1-008` | [engine/follow-jobs](engine/follow-jobs/README.md) | 7 |
| `L2-031` | `L1-008` | [engine/follow-jobs](engine/follow-jobs/README.md) | 4 |
| `L2-032` | `L1-008` | [engine/follow-jobs](engine/follow-jobs/README.md) | 3 |
| `L2-033` | `L1-009` | [actions/gate-and-approve](actions/gate-and-approve/README.md) | 4 |
| `L2-034` | `L1-009` | [actions/gate-and-approve](actions/gate-and-approve/README.md) | 5 |
| `L2-035` | `L1-009` | [actions/gate-and-approve](actions/gate-and-approve/README.md) | 5 |
| `L2-036` | `L1-009` | [actions/gate-and-approve](actions/gate-and-approve/README.md) | 6 |
| `L2-037` | `L1-009` | [actions/gate-and-approve](actions/gate-and-approve/README.md) | 5 |
| `L2-038` | `L1-009` | [actions/execute-actions](actions/execute-actions/README.md) | 4 |
| `L2-039` | `L1-009` | [actions/execute-actions](actions/execute-actions/README.md) | 4 |
| `L2-040` | `L1-009` | [actions/gate-and-approve](actions/gate-and-approve/README.md) | 6 |
| `L2-041` | `L1-010` | [web/application-shell](web/application-shell/README.md) | 5 |
| `L2-042` | `L1-010` | [web/application-shell](web/application-shell/README.md) | 4 |
| `L2-043` | `L1-010` | [web/application-shell](web/application-shell/README.md) | 6 |
| `L2-044` | `L1-010` | [web/application-shell](web/application-shell/README.md) | 3 |
| `L2-045` | `L1-011` | [channels/route-and-email](channels/route-and-email/README.md) | 5 |
| `L2-046` | `L1-011` | [channels/whatsapp](channels/whatsapp/README.md) | 7 |
| `L2-047` | `L1-011` | [channels/whatsapp](channels/whatsapp/README.md) | 6 |
| `L2-048` | `L1-011` | [channels/route-and-email](channels/route-and-email/README.md) | 6 |
| `L2-049` | `L1-012` | [security/sign-in-and-secrets](security/sign-in-and-secrets/README.md) | 7 |
| `L2-050` | `L1-012` | [security/sign-in-and-secrets](security/sign-in-and-secrets/README.md) | 3 |
| `L2-051` | `L1-012` | [actions/contain-untrusted-content](actions/contain-untrusted-content/README.md) | 5 |
| `L2-052` | `L1-012` | [actions/contain-untrusted-content](actions/contain-untrusted-content/README.md) | 6 |
| `L2-053` | `L1-012` | [actions/contain-untrusted-content](actions/contain-untrusted-content/README.md) | 5 |
| `L2-054` | `L1-012` | [actions/contain-untrusted-content](actions/contain-untrusted-content/README.md) | 4 |
| `L2-055` | `L1-013` | [platform/install-and-start](platform/install-and-start/README.md) | 5 |
| `L2-056` | `L1-013` | [platform/install-and-start](platform/install-and-start/README.md) | 4 |
| `L2-057` | `L1-013` | [platform/install-and-start](platform/install-and-start/README.md) | 4 |
| `L2-058` | `L1-014` | [engine/send-jobs](engine/send-jobs/README.md) | 4 |
| `L2-059` | `L1-014` | [engine/follow-jobs](engine/follow-jobs/README.md) | 5 |
| `L2-060` | `L1-014` | [engine/follow-jobs](engine/follow-jobs/README.md) | 4 |
| `L2-061` | `L1-014` | [platform/recovery](platform/recovery/README.md) | 3 |
| `L2-062` | `L1-014` | [platform/recovery](platform/recovery/README.md) | 3 |
| `L2-063` | `L1-014` | [channels/route-and-email](channels/route-and-email/README.md) | 5 |
| `L2-064` | `L1-014` | [memory/remember](memory/remember/README.md) | 4 |
| `L2-065` | `L1-015` | [web/application-shell](web/application-shell/README.md) | 5 |
| `L2-066` | `L1-015` | [web/application-shell](web/application-shell/README.md) | 5 |
| `L2-067` | `L1-015` | [web/application-shell](web/application-shell/README.md) | 4 |
| `L2-068` | `L1-016` | [platform/verification](platform/verification/README.md) | 5 |
| `L2-069` | `L1-016` | [web/application-shell](web/application-shell/README.md) | 4 |
| `L2-070` | `L1-016` | [chat/chat-with-a-bot](chat/chat-with-a-bot/README.md) | 5 |
| `L2-071` | `L1-017` | [platform/verification](platform/verification/README.md) | 4 |
| `L2-072` | `L1-017` | [platform/verification](platform/verification/README.md) | 4 |
| `L2-073` | `L1-018` | [platform/data-store](platform/data-store/README.md) | 5 |
| `L2-074` | `L1-018` | [platform/data-store](platform/data-store/README.md) | 4 |
| `L2-075` | `L1-018` | [platform/data-store](platform/data-store/README.md) | 4 |

## Open points

| Point | State |
| --- | --- |
| Tutti's queue time for a thinking job | not measured; the chat delay targets are unchecked |
| Restricted profiles inside a real Tutti, and on Windows | not tested ([ADR 0017](../adr/0017-research-limits.md)) |
| Routes of the Tutti permission for workflows and schedules | `<TO SUPPLY>`; Full release |
| Performance on the reference computer, Windows and Intel Macs | not measured |
| Recall quality, and text in other languages | 8 synthetic questions only ([ADR 0020](../adr/0020-embedding-model.md)) |
| Controls for confirming a marked goal, entity or life event, and for the owner number and default bot | in the [mocks](../mocks/README.md), not in the Magic Patterns file |
| Code signing of release packages | `<TO SUPPLY>`; without it macOS may ask again for Keychain access after an upgrade |
