# 064 Check the Tutti double against the client API

**Status:** Open

**Type:** Slice

**Journey:** Ask a bot for work

**Effort:** 1

## Goal

The Tutti double answers every documented route, limit and waiting reason as the recorded client API does.

## Links

- Parent epic [001 — Ask a bot for work](001-ask-a-bot-for-work.md).
- Requirements: [L2](../specs/L2.md) L2-027 AC5; L2-071 AC1.
- Design: [design: platform/verification](../detailed-designs/platform/verification/README.md), [design: engine/send-jobs](../detailed-designs/engine/send-jobs/README.md).
- Mocks: none named; this item adds no new screen state.

## Files likely to change

- `tools/tests/doubles/tutti-double.mjs`
- `tools/tests/doubles/tutti/job-book.mjs`
- `tools/tests/doubles/tutti/draft-rules.mjs`
- `tools/tests/doubles/tutti/control.mjs`
- `tools/tests/tutti-contract.test.mjs` (new)

## Acceptance test to write first

- File: `tools/tests/tutti-contract.test.mjs`
- Test: `every documented route answers as docs/client-api says`
- Expected failure before the change: the double does not yet cover every route, limit and error of docs/client-api.

## Cases

- Page objects: none; checked at the code or host boundary.
- Success: Each route, status, header and limit of docs/client-api answers in its documented shape, and the host test run calls only those routes.
- Failure: An unknown route or field answers as Tutti would and the test names it.
- Recovery: After a simulated key expiry and a `reset`, the double replays history as documented.

## Acceptance criteria

- [ ] The test above was seen to fail for that reason and now passes.
- [ ] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [ ] L2-071 AC1: Given the Tutti double, when contract tests run, then its routes, statuses, waiting reasons, key period, streams, callbacks and limits match the client API documentation at the recorded commit.
- [ ] L2-027 AC5: Given the engine calls of a test run, when inspected, then only routes in the client API are used.
- [ ] `npm ci` and `npm test` pass.
- [ ] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
