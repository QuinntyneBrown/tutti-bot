# 190 Let Tutti hold schedules and workflows when it can

**Status:** Open

**Type:** Slice

**Journey:** Let Tutti hold schedules and workflows

**Effort:** 1

## Goal

Where Tutti offers the permission, its schedules and workflows are used, else the host's own.

## Links

- Parent epic [060 — Let Tutti hold schedules and workflows](060-let-tutti-hold-schedules-and-workflows.md).
- Depends on [102](102-research-at-set-times.md).
- Requirements: [L2](../specs/L2.md) L2-032 AC1, AC2, AC3.
- Design: [design: engine/follow-jobs](../detailed-designs/engine/follow-jobs/README.md), [ADR 0020](../adr/0020-embedding-model.md).
- Mocks: none named; this item adds no new screen state.

## Files likely to change

- `src/TuttiBot.Application/Engine/IWorkScheduler.cs` (new)
- `src/TuttiBot.Application/Engine/LinkedWorkScheduler.cs` (new)
- `src/TuttiBot.Infrastructure/Engine/NativeWorkScheduler.cs` (new)
- `src/TuttiBot.Infrastructure/Engine/TuttiModule.cs`
- `tools/tests/doubles/tutti/native.mjs` (new)
- `tests/TuttiBot.Host.Tests/NativeSchedulerTests.cs` (new)

## Acceptance test to write first

- File: `tests/TuttiBot.Host.Tests/NativeSchedulerTests.cs`
- Test: `Both_implementations_give_the_same_behaviour`
- Expected failure before the change: there is no scheduler seam.

## Cases

- Page objects: none; checked at the code or host boundary.
- Success: With the permission offered by the double, behaviour matches.
- Failure: Without it the host links jobs itself and touches no other client's schedule.
- Recovery: A restart adopts only what it created.

## Acceptance criteria

- [ ] The test above was seen to fail for that reason and now passes.
- [ ] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [ ] L2-032 AC1: Given a test double that offers the permission, when a linked action or schedule runs with the native implementation, then bot behaviour matches the linking implementation.
- [ ] L2-032 AC2: Given a client without the permission, when the host runs, then it links jobs and keeps schedules itself.
- [ ] L2-032 AC3: Given the native implementation, when it controls work, then it touches only workflows and schedules it created.
- [ ] `npm ci` and `npm test` pass.
- [ ] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

Release "Full", not MVP.

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
