# 150 Keep the sidecar closed, plain and encrypted

**Status:** Completed

**Type:** Slice

**Journey:** Set up WhatsApp

**Effort:** 0.5

## Goal

The sidecar refuses callers without the secret, holds no policy and its sign-in state is unreadable without the key.

## Links

- Parent epic [035 — Set up WhatsApp](035-set-up-whatsapp.md).
- Requirements: [L2](../specs/L2.md) L2-046 AC3, AC4; L2-050 AC2.
- Design: [design: channels/whatsapp](../detailed-designs/channels/whatsapp/README.md).
- Mocks: none named; this item adds no new screen state.

## Files likely to change

- `src/whatsapp-sidecar/src/sidecar-server.ts`
- `src/whatsapp-sidecar/test/boundaries.test.mjs` (new)

## Acceptance test to write first

- File: `src/whatsapp-sidecar/test/boundaries.test.mjs`
- Test: `a request without the secret or from another address is refused`
- Expected failure before the change: the non-loopback case is not asserted.

## Cases

- Page objects: none; checked at the code or host boundary.
- Success: Signed loopback requests work and saved state needs the key.
- Failure: Missing secret, other address and a planted routing import are each refused or reported.
- Recovery: A restart with the key reads the state again.

## Acceptance criteria

- [x] The test above was seen to fail for that reason and now passes.
- [x] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [x] L2-046 AC3: Given a request to either sidecar endpoint without the secret or from a non-loopback address, when made, then it is refused.
- [x] L2-046 AC4: Given the sidecar's code, when inspected, then it holds no approval, routing or policy logic.
- [x] L2-050 AC2: Given the WhatsApp sign-in state on disk, when read without the key in the credential store, then it cannot be used.
- [x] `npm ci` and `npm test` pass.
- [x] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.

The sidecar already behaved as required, so no source file changed. The new tests were seen to fail with the peer
check, the secret check, the encryption or the reconnect after a restart removed.
