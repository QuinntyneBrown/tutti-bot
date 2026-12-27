# ADR 0003: Use Tutti's client API and keep links and schedules in the host

**Status:** Proposed by an agent. The owner has not accepted it.
**Date:** 2026-12-27

## Context

Architecture section 4 cites this record. A client token cannot create workflows or schedules. The owner decided that the MVP uses only the documented client API.

## Decision

- All engine calls go through `IEngineClient`.
- The MVP implementation uses only the documented client API. It orders jobs with `dependsOn`, waits for earlier results before it writes the next prompt, and keeps schedules itself.
- A native implementation replaces the linking and the schedules once Tutti lets the owner grant one client the permission to create and control its own workflows and schedules. That change to Tutti is the owner's to make; this repository never edits Tutti.

## Reasons

It follows the owner's decision and keeps the later move invisible to bots.

## Consequences

Linked jobs advance only while the host runs. A scheduled time missed while the host is stopped runs once at the next start.
