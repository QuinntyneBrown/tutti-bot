# Handle an unavailable credential store

An illustrated example for Tutti Bot owners. A feature needs a saved credential.

## What to check
Check that the feature works again.

## Walkthrough
- Read the reason — Look for the feature that stopped. Check whether the credential store is available.
- Protect the secret — The error should explain what failed. Keep the secret itself out of support messages.
- Restore access — Restore access to the computer’s credential store. Retry the affected feature.

These synthetic examples use narrated slides. No live action is performed.

[Run sheet](run-sheet.md) · [Slides](slides.html) · [Transcript](script.md)

## Sources
- docs/architecture.md
- docs/journeys.md
- docs/issues/215-report-credential-failures-and-recover-without-plaintext-storage.md
- docs/issues/246-surface-unavailable-credential-store.md
