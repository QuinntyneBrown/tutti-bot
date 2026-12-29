# 241 Add Settings UI to replace a rejected Tutti token

**Status:** Completed

**Type:** Slice

**Journey:** Connect to Tutti

**Effort:** 0.5

## Goal

Let the owner replace a rejected Tutti client token directly from Settings without re-running setup, immediately reopening the engine gate and resuming waiting work.

## Links

- [L2-027](../specs/L2.md#l2-027-sign-in-to-tutti-with-its-own-token)
- [send-jobs design](../detailed-designs/engine/send-jobs/README.md)

## Acceptance criteria

- [x] L2-027 AC2 — Given Tutti returns `401`, when the owner replaces the token in Settings, then an invalid token shows the `401` validation message and keeps the dialog open, while a valid token updates the credential store, clears the rejected state, and resumes waiting work.
- [x] L2-027 AC6 — The Settings page and Replace token dialog are usable across all viewport widths (360–1200 px) with no horizontal scroll and pass `expectAccessible` in both themes.

## Definition of done

- [x] Check requirements and trace coverage.
- [x] Verify journey mapping.
- [x] Check affected Magic Patterns states — uses existing `<tutti-dialog>`, `<tutti-form-field>`, `<tutti-text-field>` patterns.
- [x] Check HTML mocks in both themes.
- [x] Verify component and token reuse — `@tutti/components` tokens only.
- [x] Review detailed design.
- [x] Demonstrate a failing acceptance test, implement and run npm test.
- [x] Update requirements, issue and epic.

## Notes

`EngineConnection.ConnectAsync` already calls `gate.Open()`, `status.Report(EngineState.Connected)`, `sender.Resume()`, and `changes.Publish("health")`. Also added the missing `TokenRejected` condition banner in `EngineStatusSource` linking directly to `/settings`.

Verified: `TuttiBot.Architecture.Tests` (39/39), style lint (3/3), Angular production build, and Playwright E2E `token-replace.spec.ts` (1/1) & `settings-profiles.spec.ts` (2/2).
