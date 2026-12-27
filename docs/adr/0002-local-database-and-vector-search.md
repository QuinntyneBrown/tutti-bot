# ADR 0002: SQLite with vector search inside the host

**Status:** Proposed by an agent. The owner has not accepted it.
**Date:** 2026-12-27

## Context

Architecture sections 1 and 5 require a local database and vector search. Neither product is named.

## Decision

- One SQLite database in the owner's application data folder, in write-ahead logging mode, with versioned migrations.
- Vectors are stored as blobs beside their memories. The host compares them in process by exact cosine similarity, filtered by bot ID before any comparison.
- Vector search sits behind an interface.

## Reasons

- One file, no server and no port. It works the same on Windows and macOS and in temporary test folders.
- One owner's memories number in thousands. Exact search over 10,000 vectors of a few hundred dimensions is within the recall target in ADR 0011 and needs no native extension.

## Consequences

An index or a vector extension can replace the comparison later without changing MemoryService's callers. The database is not encrypted by Tutti Bot. It relies on file permissions for the owner only and on the computer's disk encryption.
