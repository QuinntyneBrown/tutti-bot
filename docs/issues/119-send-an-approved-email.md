# 119 Send an approved email

**Status:** Completed

**Type:** Slice

**Journey:** Send an email

**Effort:** 1

## Goal

The bot proposes an email; after approval the host sends exactly that content.

## Links

- Parent epic [018 — Send an email](018-send-an-email.md).
- Depends on [115](115-ask-again-when-the-content-changes.md), [118](118-store-mail-settings-and-send-over-tls.md).
- Requirements: [L2](../specs/L2.md) L2-039 AC1, AC2; L2-048 AC2, AC3, AC4, AC5.
- Design: [design: actions/execute-actions](../detailed-designs/actions/execute-actions/README.md), [design: channels/route-and-email](../detailed-designs/channels/route-and-email/README.md).
- Mocks: [approvals/approving](../mocks/pages/approvals/approving.html), [approvals/default](../mocks/pages/approvals/default.html).

## Files likely to change

- `src/TuttiBot.Application/Email/EmailSendKind.cs` (new)
- `src/TuttiBot.Application/Email/EmailSendHandler.cs` (new)
- `src/TuttiBot.Application/Email/MailValidator.cs` (new)
- `src/TuttiBot.Application/Email/EmailModule.cs` (new)
- `src/TuttiBot.Application/Actions/AttachmentStore.cs`
- `tests/TuttiBot.Host.Tests/EmailSendTests.cs` (new)

## Acceptance test to write first

- File: `tests/TuttiBot.Host.Tests/EmailSendTests.cs`
- Test: `The_sent_message_equals_the_approved_content`
- Expected failure before the change: there is no handler.

## Cases

- Page objects: none; checked at the code or host boundary.
- Success: The fake SMTP server receives the approved recipient, subject, body and attachments.
- Failure: Line breaks in a recipient or subject are rejected; no inbound mail is read; no job holds a credential.
- Recovery: A refused connection ends Failed and can be asked again.

## Acceptance criteria

- [x] The test above was seen to fail for that reason, with the kind and handler not registered, and now passes.
- [x] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [x] L2-039 AC1: Given any job prompt or draft, when inspected, then it holds no email, WhatsApp, payment or account credential.
- [x] L2-039 AC2: Given an approved `email.send`, when it runs, then the host sends it and no Tutti job does.
- [x] L2-048 AC2: Given an approved `email.send`, when sent, then recipient, subject, body and attachments equal the approved content.
- [x] L2-048 AC3: Given a server without valid TLS, when connecting, then nothing is sent.
- [x] L2-048 AC4: Given a recipient or subject containing line breaks, when validated, then it is rejected.
- [x] L2-048 AC5: Given incoming email, when it exists, then the MVP does not read it.
- [x] The screen matches the named mock states and passes the accessibility check in both themes.
- [x] `npm ci` and `npm test` pass (run where IPv6 is absent, so the two IPv6 cases of `StartFailureTests` could not run).
- [x] The change is UTF-8 text, tests included, with no binary file. It is 48 KiB: it was committed directly, so the 24 KiB limit for patches passed between jobs was not needed.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
