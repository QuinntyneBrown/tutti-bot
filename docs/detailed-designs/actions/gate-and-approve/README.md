# Gate actions, approve exact content and log them

## Overview

The model proposes and C# code decides. Every proposal passes `ActionGate`, which checks its kind and values,
applies the policy and either runs it or asks the owner. The owner's approval is bound to the exact content
shown.

**action** — saved proposal with a kind, typed values, a reason and a state

**outside action** — action that reaches beyond the laptop and cannot be undone: email, sign-up, spending

**approval request** — record of the content shown to the owner, with its digest, reply code and expiry

The test scenarios for every acceptance criterion are in [tests.md](tests.md).

## Description

**Registry.** `ActionKindRegistry` holds, for each kind, a values type, a validator, a handler, the default
policy and whether it is an outside action or runs on an unrestricted agent
([ADR 0010](../../../adr/0010-actions-policy-and-approvals.md)). `agent` values may hold no extra field.

| Kind | Values | Default | Outside | Unrestricted |
| --- | --- | --- | --- | --- |
| `message.owner` | `text` | run | no | no |
| `research.run` | `question`, `watchItemIds` | run | no | no |
| `photos.edit` | `files`, `instruction` | run | no | yes |
| `watchlist.add`, `watchlist.update` | item fields | run | no | no |
| `records.query` | `query`, `arguments` | run | no | no |
| `records.write` | `type`, fields | run | no | no |
| `records.delete` | `type`, `id` | ask | no | no |
| `goal.progress` | `goalId`, `note` | run | no | no |
| `goal.change` | `goalId`, fields | ask | no | no |
| `job.run` | `title`, `prompt` | ask | no | yes |
| `email.send` | `to`, `subject`, `body`, `attachments` | ask | yes | no |
| `account.signup`, `money.spend` | details, price | ask | yes | no |

**Gate.** The step's transaction saves each proposal as `Proposed` with its reason. `ActionGate.Decide` then
checks and decides each in one transaction:

1. policy = the bot's override, else the owner's default, else `DefaultPolicy` (ADR 0010; unlisted kinds ask).
   `IPolicyStore` only reads;
2. if the wake-up is tainted and the kind is outside, unrestricted, `research.run` or `goal.change`, the result
   is `ask` whatever the policy says;
3. run: `Proposed → Running`; ask: `Proposed → Waiting` with an `Approval` and a notice.

After a stop, `Decide` reruns a `Running` action only if its handler is `SafeToRepeat`, as
`message.owner` is (proposed by an agent).

An unregistered kind or invalid values move the proposal to `action_log` with why, and nothing else happens. Text in
the answer about approval has no field to land in. Only `ActionGate` calls handlers.

**States.** `ActionState` allows exactly these moves; `TryTransition` is a compare-and-set update, so a
second writer changes nothing.

| From | To |
| --- | --- |
| Proposed | Running, Waiting |
| Waiting | Running, Declined, Expired |
| Running | Done, Failed |

**Exact content.** `ContentDigest` is SHA-256 over a canonical JSON of kind, bot ID, values and the SHA-256 of
each attachment. Attachments are copied into the data folder when the action is proposed. The request shows
the digested content. `Approve(requestId, digest)` recomputes the digest from the current action and files
before `Waiting → Running`. On a mismatch the request becomes `Superseded`, the action stays `Waiting` with a
new request, and the API answers `409` with it. The handler receives the content parsed from the approved
snapshot, not from the model. If a stop came between the approval and the run and a file changed meanwhile, that
action ends as `Failed` without running and the same action is made anew with its own request, because `Running`
never goes back to `Waiting` (proposed by an agent).

**Expiry.** A request lives `approvalLifetimeHours` (default 24, 1 to 168). `ApprovalExpiry` runs at start,
before any answer is accepted, and every minute. Each answer also checks the time.

**Policy editing.** Only `PUT /api/policy` and `PUT /api/bots/{id}/policy` write policy. No action kind does.
The screen lists the registered kinds only, so `photos.edit`, `job.run`, `account.signup` and `money.spend` appear once
they are built (proposed by an agent). An expired request says that it was not answered in time, not after how many
hours, because the lifetime may have changed since.

**Log.** `action_log` gets one entry when an action ends or is rejected: bot, kind, content, reason, policy result,
approval decision and channel, outcome, times. A database trigger writes it in the transaction that ends the action, so
no handler can forget it and a restart adds none (proposed by an agent). The API offers `GET /api/log` with `bot`, `kind`, `outcome` and `page`
of 50, and no route that changes an entry.

**UI.** `ApprovalsPage` lists requests beside the chosen one
([ADR 0016](../../../adr/0016-screen-design.md)): `approval-list` and `approval-detail`, which shows bot, kind,
reason, expiry and the whole content with no truncation. `ActionLogPage` has `log-filters`, `log-table` and
`log-entry-drawer`. `PolicyPage` edits defaults, overrides and the lifetime.

## Requirements

| L2 ID | Refines (L1) | Requirement |
|-------|--------------|-------------|
| `L2-033` | `L1-009` | Every proposed action must have a kind from a registry, typed values and a reason, and C# code alone must decide whether it runs. |
| `L2-034` | `L1-009` | The policy must map each action kind to run or ask, a bot must be able to override the defaults, and a kind without an entry must ask. |
| `L2-035` | `L1-009` | An action must move only along Proposed, Running or Waiting, then Done, Failed, Declined or Expired, as the architecture's state diagram shows. |
| `L2-036` | `L1-009` | An action set to ask must reach its handler only with an approval that matches the exact content shown. |
| `L2-037` | `L1-009` | A request must expire when it is older than its lifetime, 24 hours by default. |
| `L2-040` | `L1-009` | Every action must be logged with its reason, policy result and outcome. |

## Diagrams

### System context

The owner answers on the web or by WhatsApp code; the model has no path to an approval.

![System context — Gate actions, approve exact content and log them](diagrams/c4-context.png)

### Containers

Approval state lives only in the host and its database.

![Containers — Gate actions, approve exact content and log them](diagrams/c4-container.png)

### Components

The gate is the single caller of every handler.

![Components — Gate actions, approve exact content and log them](diagrams/c4-component.png)

### Class structure

The action holds its state; the approval holds what was shown.

![Class structure — Gate actions, approve exact content and log them](diagrams/class-structure.png)

### Behaviour — gate a proposal

Taint overrides a policy of run for outside, unrestricted and research kinds.

![Behaviour — gate a proposal — Gate actions, approve exact content and log them](diagrams/sequence-gate.png)

### Behaviour — approve exact content

The digest is recomputed before the action may run, and once only.

![Behaviour — approve exact content — Gate actions, approve exact content and log them](diagrams/sequence-approve.png)
