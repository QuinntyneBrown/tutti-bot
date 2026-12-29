# 236 Wire job.run general job action kind with exact approved prompt

**Status:** Completed

**Type:** Slice

**Journey:** Approve a general job

**Effort:** 0.5

## Goal

Wire `job.run` behind `ActionGate` so proposed general Tutti jobs always require owner approval (including when tainted), submit the exact approved prompt as a `localOnly` `General` job, and post the result back to the bot's chat.

## Links

- [L2-052](../specs/L2.md#l2-052-untrusted-content-causes-no-outside-action)
- [L2-028](../specs/L2.md#l2-028-create-jobs)
- [ADR 0010](../adr/0010-actions-policy-and-approvals.md)

## Acceptance criteria

- [x] L2-052 AC6 — Given `job.run` is proposed under default policy or from untrusted text (even if overridden to run), when gated, then it waits for owner approval.
- [x] Given the owner approves `job.run`, when it executes, then a `RequestPurpose.General` job is queued with `localOnly: true` and the exact approved prompt.
- [x] Given the job completes, when its result arrives, then the action transitions to `Done` and the result is posted in the bot's chat once.

## Definition of done

- [x] Check requirements and trace coverage.
- [x] Verify journey mapping.
- [ ] Check affected Magic Patterns states — N/A: uses existing approval card and chat UI.
- [ ] Check HTML mocks in both themes — N/A: no UI change.
- [ ] Verify component and token reuse — N/A: no UI change.
- [x] Review detailed design.
- [x] Demonstrate a failing acceptance test, implement and run npm test.
- [x] Update requirements, issue and epic.

## Notes

Uses the canonical `job.run` kind name from ADR 0010, `ActionTitle.cs`, `approval-words.ts`, and `HostileContentTests.cs`. Also updates `RecordingActions.RemoveOutside()` so `HostileContentTests` keeps overriding cleanly.

Verified: `GeneralJobTests` & `HostileContentTests` (4/4), `TuttiBot.Architecture.Tests` (39/39), `TuttiBot.Application.Tests` (57/57).
