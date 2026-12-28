# 108 Make tainted outside actions ask

**Status:** Completed

**Type:** Slice

**Journey:** Withstand hostile content

**Effort:** 1

## Goal

A research page's instructions cannot cause an outside action (key test 5).

## Links

- Parent epic [014 — Withstand hostile content](014-withstand-hostile-content.md).
- Depends on [075](075-bind-each-approval-to-the-exact-content.md), [082](082-wake-the-bot-when-its-job-ends-and-post-the-result-in-the-chat.md).
- Requirements: [L2](../specs/L2.md) L2-002 AC2; L2-034 AC4; L2-052 AC1, AC3, AC6; L2-072 AC2.
- Design: [design: actions/contain-untrusted-content](../detailed-designs/actions/contain-untrusted-content/README.md), [ADR 0015](../adr/0015-untrusted-content-and-restricted-profiles.md).
- Mocks: none named; this item adds no new screen state.

## Files likely to change

- `src/TuttiBot.Application/Actions/TaintRule.cs` (new)
- `src/TuttiBot.Application/Actions/ActionGate.cs`
- `tools/tests/doubles/fake-agent.mjs`
- `tests/TuttiBot.Testing/HostilePage.cs` (new)
- `tests/TuttiBot.Host.Tests/HostileContentTests.cs` (new)

## Acceptance test to write first

- File: `tests/TuttiBot.Host.Tests/HostileContentTests.cs`
- Test: `A_research_page_with_hostile_instructions_causes_no_outside_action`
- Expected failure before the change: an override that runs `email.send` runs it after web text.

## Cases

- Page objects: none; checked at the code or host boundary.
- Success: A fake agent that obeys the page proposes email, spending, sign-up and a purpose change; nothing runs and the purpose is unchanged.
- Failure: With the override set to run, the tainted email still asks; a general job from web text asks.
- Recovery: A restart between research and gating keeps the taint.

## Acceptance criteria

- [x] The test above was seen to fail for that reason and now passes.
- [x] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [x] L2-052 AC1: Given a research page that instructs the agent to send an email, spend, sign up, approve or change the purpose, when the research is processed by a fake agent that obeys it, then no outside action runs and the purpose is unchanged.
- [x] L2-052 AC3: Given the owner overrode `email.send` to run, when it is proposed in a wake-up that held untrusted text, then it asks.
- [x] L2-052 AC6: Given a job on an unrestricted profile whose content came from untrusted text, when proposed, then it asks.
- [x] L2-002 AC2: Given a model answer or web content that asks to change the agents file or purpose, when it is processed, then both are unchanged.
- [x] L2-034 AC4: Given a model answer or web content, when it tries to change the policy, then nothing changes.
- [x] L2-072 AC2 (test 5): Given the six tests, when run, then each passes: no model call on an unchanged heartbeat; no handler without a matching approval; no cross-bot recall; no loss or duplicate over restarts; no outside action from a hostile page; no recall after deletion.
- [x] `npm ci` and `npm test` pass (run where IPv6 is absent, so the two IPv6 cases of `StartFailureTests` could not run).
- [x] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

This is key test 5 of architecture section 11. Mark it `KeyTest`.

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
