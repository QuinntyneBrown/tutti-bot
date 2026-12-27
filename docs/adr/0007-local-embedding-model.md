# ADR 0007: A local embedding model in the host

**Status:** Proposed by an agent. The owner has not accepted it.
**Date:** 2026-12-27

## Context

Architecture section 6 needs a model apart from the agent CLIs for vectors and prefers a local one. None is chosen.

## Decision

An in-process ONNX sentence-embedding model behind an `IEmbeddingModel` interface. The first candidate is `all-MiniLM-L6-v2` (384 dimensions, Apache 2.0). The installer places the model file and checks its SHA-256 digest. The host never downloads it at run time. Each vector records the model that made it.

## Reasons

Text stays on the laptop and there is no charge per call, as the architecture asks. It needs no separate server.

## Consequences

Recall quality on the owner's text, including languages other than English, is not measured. Changing the model re-indexes every memory. Tests use a deterministic fake.
