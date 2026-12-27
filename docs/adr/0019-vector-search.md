# ADR 0019: Exact vector search in the host, with no vector extension

**Status:** Proposed by an agent. The owner has not accepted it.
**Date:** 2026-12-27

## Context

Architecture section 6 needs vector search. [ADR 0002](0002-local-database-and-vector-search.md) proposes exact
comparison in process. This record measures it.

## Decision

- Each vector is a 1,536-byte blob (384 little-endian 32-bit floats, length one) in the memory's row.
- `IMemoryVectorIndex` reads the rows of one bot, computes dot products with `System.Numerics.Tensors` 10.0.0
  (MIT) and keeps the best results in a bounded priority queue.
- Vectors are not cached in memory.

## Measured

On 2026-12-27, Apple M5 Pro, macOS 26.5.1, .NET 10, 1-minute load average about 21 because other jobs ran.
A temporary database held 20 bots with 10,000 random vectors each.

| Measure | Result |
| --- | --- |
| Best 8 of one bot's 10,000 vectors, 1,000 runs, two series | median 18 to 20 ms, 95th percentile 27 to 39 ms |
| Database size with 200,000 vectors and no memory text | 394 MB |

The target of [ADR 0011](0011-schedules-limits-and-performance.md) is 200 ms. It was not measured on the
reference computer of 8 GB and 4 cores, or on Windows. L2-068 keeps that measurement as a test.

## Reasons

The result is well inside the target and needs no native extension. Reading from the database keeps the
host within its memory target: cached, 200,000 vectors alone would take about 300 MB of the 500 MB.

## Alternatives

- `sqlite-vec` (MIT or Apache-2.0): version 0.1.9, before 1.0, with no Windows Arm64 build among its release
  files.
- A separate vector store: a second server and a second copy of the text to erase on deletion.

## Consequences

Recall time grows in proportion to one bot's memory count. A bot with far more than 10,000 memories needs a
new decision. MemoryService callers do not change.
