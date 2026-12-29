# 234 Register money.spend and account.signup action kinds and refusal handler

**Status:** Completed

**Type:** Slice

**Journey:** Request spending or a sign-up

**Effort:** 0.25

## Goal

Register `money.spend` and `account.signup` so both always ask for owner approval and, once approved, fail cleanly stating that nothing can carry them out without spending money or signing up.

## Links

- [L2-039](../specs/L2.md#l2-039-the-host-performs-outside-actions)
- [L2-034](../specs/L2.md#l2-034-policy)
- [execute-actions design](../detailed-designs/actions/execute-actions/README.md)

## Acceptance criteria

- [x] L2-039 AC3 — Given `money.spend` or `account.signup` is proposed, when gated under default policy, then it waits for owner approval; when approved, it transitions to `Failed` with a host message stating that nothing can carry it out, and nothing is spent or signed up.
- [x] Both action kinds are validated for shape and logged with their outcome.

## Definition of done

- [x] Check requirements and trace coverage.
- [x] Verify journey mapping.
- [ ] Check affected Magic Patterns states — N/A: uses existing approval card and chat host message patterns.
- [ ] Check HTML mocks in both themes — N/A: no UI change.
- [ ] Verify component and token reuse — N/A: no UI change.
- [x] Review detailed design.
- [x] Demonstrate a failing acceptance test, implement and run npm test.
- [x] Update requirements, issue and epic.

## Notes

`DefaultPolicy.For` already returns `PolicyDecision.Ask` for both `money.spend` and `account.signup`. Updated `RecordingActions.RemoveOutside()` and `HostileContentTests` so the test double replaces the newly registered real outside-action kinds cleanly without duplicate dictionary keys.

Verified: `TuttiBot.Domain.Tests` (34/34), `TuttiBot.Application.Tests` (57/57), `TuttiBot.Infrastructure.Tests` (36/36), `TuttiBot.Architecture.Tests` (39/39), and `TuttiBot.Host.Tests` (398/399 — only `ReplyDelayTests.The_host_share_of_100_replies_is_at_most_one_second_at_the_95th_percentile` exceeded 1000 ms at 2172 ms due to unrelated high-CPU `node` processes running on this shared host). Also passed all node, design-system, contrast, designs, journeys, Angular, and sidecar tests.
