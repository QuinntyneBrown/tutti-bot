# 125 Pause proactive work when the agent is signed out or at its limit

**Status:** Completed

**Type:** Slice

**Journey:** Restore a signed-out or limited agent

**Effort:** 1

## Goal

Tutti's message is shown unchanged and timers send nothing until work resumes.

## Links

- Parent epic [021 — Restore a signed-out or limited agent](021-restore-a-signed-out-or-limited-agent.md).
- Depends on [124](124-ride-out-a-tutti-outage.md).
- Requirements: [L2](../specs/L2.md) L2-059 AC1, AC2, AC3, AC4, AC5; L2-072 AC3.
- Design: [design: engine/follow-jobs](../detailed-designs/engine/follow-jobs/README.md).
- Mocks: [chat/agent-signed-out](../mocks/pages/chat/agent-signed-out.html), [chat/agent-limit](../mocks/pages/chat/agent-limit.html), [bots/agent-limit](../mocks/pages/bots/agent-limit.html), [bots/agent-signed-out](../mocks/pages/bots/agent-signed-out.html), [jobs/agent-limit](../mocks/pages/jobs/agent-limit.html), [jobs/agent-signed-out](../mocks/pages/jobs/agent-signed-out.html), [meetings/agent-limit](../mocks/pages/meetings/agent-limit.html), [health/agent-limit](../mocks/pages/health/agent-limit.html), [health/agent-signed-out](../mocks/pages/health/agent-signed-out.html), [health/agent-failing](../mocks/pages/health/agent-failing.html).

## Files likely to change

- `src/TuttiBot.Application/Engine/AgentStateMonitor.cs` (new)
- `src/TuttiBot.Application/Engine/ProactiveGate.cs` (new)
- `src/TuttiBot.Application/Engine/EngineModule.cs`
- `src/TuttiBot.Application/Status/AgentStatusSource.cs` (new)
- `src/TuttiBot.Host/Background/HeartbeatService.cs`
- `tests/TuttiBot.Host.Tests/AgentStateTests.cs` (new)
- `tests/e2e/journeys/agent-state.spec.ts` (new)
- `tests/e2e/pages/shell-page.ts`

## Acceptance test to write first

- File: `tests/TuttiBot.Host.Tests/AgentStateTests.cs`
- Test: `While_signed_out_no_proactive_job_is_sent_and_messages_are_kept`
- Expected failure before the change: heartbeats still send.

## Cases

- Page objects: `shell-page.ts`.
- Success: `ShellPage.banner('agent')` shows the message.
- Failure: Three custom failures in a row pause.
- Recovery: A reset time passing or a job running resumes.

## Acceptance criteria

- [x] The test above was seen to fail for that reason, with the pause taken out of the heartbeat and the wake-ups, and now passes.
- [x] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [x] L2-059 AC1: Given `waiting.reason` is `agent-signed-out` or `agent-limit`, when seen, then the UI shows Tutti's message unchanged.
- [x] L2-059 AC2: Given that state, when timers or research times arrive, then no new proactive job is sent; owner messages are still accepted and show the reason.
- [x] L2-059 AC3: Given the reset time passes or a queued job starts running, when observed, then proactive work resumes.
- [x] L2-059 AC4: Given a custom profile fails for this cause without that reason, when the job fails, then its summary is shown and proactive work pauses after 3 such failures in a row.
- [x] L2-059 AC5: The screens this item changes are usable at 360, 576, 768, 992 and 1200 px, with no sideways scroll or clipped control.
- [x] L2-072 AC3 (agent signed out): Given each of the six rows of the failure table, when its test runs, then the stated behaviour is observed.
- [x] The screen matches the named mock states and passes the accessibility check in both themes.
- [x] `npm ci` and `npm test` pass (run where IPv6 is absent, so the two IPv6 cases of `StartFailureTests` could not run).
- [x] The change is UTF-8 text, tests included, with no binary file. It is 39 KiB: it was committed directly, so the 24 KiB limit for patches passed between jobs was not needed.

## Notes

This is the "agent signed out" failure row. Mark it `FailureRow`.

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
