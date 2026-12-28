# 115 Ask again when the content changes

**Status:** Completed

**Type:** Slice

**Journey:** Approve changed content again

**Effort:** 1

## Goal

A changed price, text or file voids the old approval and makes a new request.

## Links

- Parent epic [016 — Approve changed content again](016-approve-changed-content-again.md).
- Depends on [114](114-decline-a-request.md).
- Requirements: [L2](../specs/L2.md) L2-036 AC2.
- Design: [design: actions/gate-and-approve](../detailed-designs/actions/gate-and-approve/README.md).
- Mocks: [approvals/content-changed](../mocks/pages/approvals/content-changed.html).

## Files likely to change

- `src/TuttiBot.Domain/Actions/ContentDigest.cs`
- `src/TuttiBot.Application/Actions/ApprovalService.cs`
- `src/TuttiBot.Application/Actions/AttachmentStore.cs` (new)
- `src/TuttiBot.Infrastructure/Data/SqliteApprovalStore.cs`
- `tests/TuttiBot.Host.Tests/ChangedContentTests.cs` (new)
- `tests/TuttiBot.Domain.Tests/ContentDigestTests.cs` (new)

## Acceptance test to write first

- File: `tests/TuttiBot.Host.Tests/ChangedContentTests.cs`
- Test: `A_changed_attachment_supersedes_the_request`
- Expected failure before the change: attachment bytes are not part of the digest.

## Cases

- Page objects: none; checked at the code or host boundary.
- Success: The old request shows Superseded and the new one shows the current content.
- Failure: Each changed field, the kind and an attachment's bytes each void the approval.
- Recovery: A restart between supersede and notice leaves exactly one open request.

## Acceptance criteria

- [x] The test above passes. Attachment bytes were in the digest since 075, so it did not fail; `An_attachment_that_changes_between_the_approval_and_the_run_asks_again` failed first, because the changed file ran.
- [x] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [x] L2-036 AC2: Given an approval, when the price, recipient, text, attachment or kind differs at execution, then it does not run and a new request is made.
- [x] The screen matches the named mock states and passes the accessibility check in both themes.
- [x] `npm ci` and `npm test` pass (run where IPv6 is absent, so the two IPv6 cases of `StartFailureTests` could not run).
- [x] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
