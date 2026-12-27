# ADR 0010: Action kinds, default policy and approvals

**Status:** Proposed by an agent. The owner has not accepted it.
**Date:** 2026-12-27

## Context

Architecture section 3 says the host rejects unknown actions. Section 7 says unknown kinds ask. It does not list the kinds, the default policy, the approval lifetime or the reply format.

## Decision

The two sentences apply to different things. A kind with no registered handler cannot run and is rejected. A kind with a handler but no policy entry asks.

| Kind | Default | Outside action |
| --- | --- | --- |
| `message.owner` | run | no |
| `research.run` | run | no |
| `photos.edit` | run, writing new files only | no |
| `watchlist.add`, `watchlist.update` | run | no |
| `records.query` (a defined query) | run | no |
| `records.write` | run | no |
| `records.delete` | ask | no |
| `goal.progress` | run | no |
| `goal.change` | ask | no |
| `job.run` (a general Tutti job) | ask | no |
| `email.send` | ask | yes |
| `account.signup` | ask | yes |
| `money.spend` | ask | yes |

- Only the owner changes the policy or a bot's override. No model output can.
- The MVP cannot sign up or spend. `account.signup` and `money.spend` have registered handlers that only report that nothing can carry them out, so those kinds ask rather than being rejected.
- An approval binds a digest of the exact content shown. It expires after 24 hours, configurable from 1 to 168.
- On WhatsApp the reply is `YES <code>` or `NO <code>`, with a 6-character single-use code. Content too long to show in full is approved in the UI only.
- An outside action whose outcome is unclear becomes Failed with an "outcome unclear" mark. The owner decides whether to try again, which needs a new approval.

## An exception to "jobs only gather or prepare"

Section 8 says jobs only gather or prepare. `photos.edit` and `job.run` run on an unrestricted Tutti agent, so Tutti Bot cannot enforce that for them: such an agent can send or spend with whatever is signed in on the laptop. The host gives them no credential, tells them to only prepare, gives photo jobs copies of the files, asks for every `job.run`, and asks for either kind when its content is untrusted. The owner can set `photos.edit` to ask.

## Reasons

It reads both sentences of the architecture as written, keeps its state diagram, and puts every action that is hard to undo behind the owner. Spending and signing up have no described means, so inventing one would add scope.

## Consequences

`photos.edit` runs on an unrestricted Tutti profile; ADR 0015 makes it ask when its content is untrusted.
