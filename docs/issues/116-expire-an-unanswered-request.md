# 116 Expire an unanswered request

**Status:** Completed

**Type:** Slice

**Journey:** Find a request expired

**Effort:** 0.5

## Goal

A request older than its lifetime expires and can no longer run.

## Links

- Parent epic [017 — Find a request expired](017-find-a-request-expired.md).
- Depends on [115](115-ask-again-when-the-content-changes.md).
- Requirements: [L2](../specs/L2.md) L2-036 AC4; L2-037 AC1, AC2, AC3.
- Design: [design: actions/gate-and-approve](../detailed-designs/actions/gate-and-approve/README.md), [design: platform/recovery](../detailed-designs/platform/recovery/README.md).
- Mocks: none named; this item adds no new screen state.

## Files likely to change

- `src/TuttiBot.Application/Actions/ApprovalExpiry.cs` (new)
- `src/TuttiBot.Application/Actions/ApprovalService.cs`
- `src/TuttiBot.Application/Actions/IApprovalStore.cs`
- `src/TuttiBot.Infrastructure/Data/SqliteApprovalStore.cs`
- `src/TuttiBot.Host/Background/ApprovalExpiryService.cs` (new)
- `src/TuttiBot.Host/Background/ApprovalExpiryServiceModule.cs` (new)
- `tests/TuttiBot.Host.Tests/ExpiryTests.cs` (new)

## Acceptance test to write first

- File: `tests/TuttiBot.Host.Tests/ExpiryTests.cs`
- Test: `A_request_that_expired_while_stopped_is_expired_before_any_approval`
- Expected failure before the change: requests never expire.

## Cases

- Page objects: none; checked at the code or host boundary.
- Success: After 24 hours on the fake clock the request is Expired.
- Failure: An approval that arrives late runs nothing and says it expired.
- Recovery: A start after the expiry marks it before the API accepts answers.

## Acceptance criteria

- [x] The test above was seen to fail for that reason and now passes.
- [x] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [x] L2-037 AC1: Given a request made 24 hours ago, when the check runs, then it becomes Expired and the owner sees it as expired.
- [x] L2-037 AC2: Given an expired request, when an approval arrives, then nothing runs and the reply says it expired.
- [x] L2-037 AC3: Given expiry passed while the host was stopped, when the host starts, then the request is Expired before any approval is accepted.
- [x] L2-036 AC4 (expired): Given an approval used once or already declined or expired, when used again, then nothing runs.
- [x] `npm ci` and `npm test` pass (run where IPv6 is absent, so the two IPv6 cases of `StartFailureTests` could not run).
- [x] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
