# ADR 0006: Create each job once, also after 24 hours

**Status:** Proposed by an agent. The owner has not accepted it.
**Date:** 2026-12-27

## Context

Architecture section 4 derives `Idempotency-Key` from the saved action so that a retry cannot create a second job. Tutti keeps a job's key for 24 hours.

## Decision

- Every job, including thinking, memory and minutes jobs that no action asked for, is first saved as an engine request with its own ID. Below, "action ID" means that ID.
- Before the first send, the host saves the request's exact body and key. A retry sends the same bytes. The callback secret is derived from a master secret in the credential store and the action ID, so no secret is stored with the body.
- The job title ends with the action ID. `dedupKey` is the action ID.
- When the outcome of a send is unknown, the host first lists its jobs with `q=<action ID>`. If it finds the job, it adopts that job ID. Only if it finds none does it send again.
- If the list cannot be read, the host does not send.

## Reasons

The list shows jobs long after the key expires, so this keeps the architecture's promise without a change to Tutti.

## Consequences

Action IDs are visible in Tutti's job list. A job that Tutti no longer lists could be created again; the host therefore tells the owner, and asks before resending, when an unknown send is older than 7 days.
