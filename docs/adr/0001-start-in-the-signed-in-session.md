# ADR 0001: Start Tutti Bot in the owner's signed-in session

**Status:** Proposed by an agent. The owner has not accepted it.
**Date:** 2026-12-27

## Context

Architecture section 9 cites this record. Tutti's engine runs inside the owner's signed-in session so that it can use the agent CLIs' sign-ins. The host also needs the owner's credential store.

## Decision

Tutti Bot starts the same way: a per-user scheduled task at sign-in on Windows and a per-user LaunchAgent on macOS. It runs with the owner's rights and no more. Installation needs no administrator account. The host starts, watches and restarts the sidecar.

## Reasons

- The architecture states that Tutti Bot should start as Tutti does.
- Windows Credential Manager and the macOS Keychain belong to the signed-in user.
- A system service would run as another account and could not reach those stores or Tutti's sign-ins.

## Consequences

The bots start when the owner signs in, not at the lock screen after a reboot. Wake-ups that fall due while nobody is signed in run once at the next start.
