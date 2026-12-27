# 155 Decide a request on WhatsApp

**Status:** Open

**Type:** Slice

**Journey:** Decide a request on WhatsApp

**Effort:** 1

## Goal

`YES code` or `NO code` decides once, with limits on wrong codes and long content.

## Links

- Parent epic [037 — Decide a request on WhatsApp](037-decide-a-request-on-whatsapp.md).
- Depends on [126](126-try-an-unclear-send-again-only-with-a-new-approval.md), [154](154-chat-with-bots-on-whatsapp.md).
- Requirements: [L2](../specs/L2.md) L2-047 AC3, AC4, AC5, AC6.
- Design: [design: channels/whatsapp](../detailed-designs/channels/whatsapp/README.md), [design: actions/gate-and-approve](../detailed-designs/actions/gate-and-approve/README.md).
- Mocks: [channels/approvals-paused](../mocks/pages/channels/approvals-paused.html), [notice phone-message/approval](../mocks/notifications/phone-message/approval.html), [notice phone-message/approval-long](../mocks/notifications/phone-message/approval-long.html), [notice phone-message/approved](../mocks/notifications/phone-message/approved.html), [notice phone-message/declined](../mocks/notifications/phone-message/declined.html), [notice phone-message/code-wrong](../mocks/notifications/phone-message/code-wrong.html), [notice phone-message/code-expired](../mocks/notifications/phone-message/code-expired.html), [notice phone-message/approvals-paused](../mocks/notifications/phone-message/approvals-paused.html), [notice phone-message/email-approved](../mocks/notifications/phone-message/email-approved.html).

## Files likely to change

- `src/TuttiBot.Application/Channels/ApprovalCodes.cs` (new)
- `src/TuttiBot.Application/Channels/WhatsAppInbound.cs`
- `src/TuttiBot.Application/Channels/ApprovalMessage.cs` (new)
- `src/TuttiBot.Application/Actions/ApprovalService.cs`
- `src/TuttiBot.Infrastructure/Data/SqliteApprovalStore.cs`
- `src/tutti-bot-web/projects/app/src/app/features/channels/whatsapp-panel/whatsapp-panel.ts`
- `src/tutti-bot-web/projects/app/src/app/features/channels/whatsapp-panel/whatsapp-panel.html`
- `src/tutti-bot-web/projects/app/src/app/features/channels/whatsapp-panel/whatsapp-panel.scss`
- `tests/TuttiBot.Host.Tests/WhatsAppApprovalTests.cs` (new)

## Acceptance test to write first

- File: `tests/TuttiBot.Host.Tests/WhatsAppApprovalTests.cs`
- Test: `A_code_decides_once_and_five_wrong_codes_pause`
- Expected failure before the change: codes are not issued.

## Cases

- Page objects: none; checked at the code or host boundary.
- Success: YES runs once; NO declines.
- Failure: Unknown, used or expired codes run nothing; long content offers no code.
- Recovery: A restart keeps the pause and the codes.

## Acceptance criteria

- [ ] The test above was seen to fail for that reason and now passes.
- [ ] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [ ] L2-047 AC3: Given `YES <code>` or `NO <code>` from the owner for an open request, when received, then it is approved or declined once.
- [ ] L2-047 AC4: Given an unknown, used or expired code, when received, then nothing runs and the reply says so.
- [ ] L2-047 AC5: Given 5 wrong codes within 10 minutes, when another arrives, then WhatsApp approvals pause for 10 minutes and the UI says so.
- [ ] L2-047 AC6: Given content too long to show in full in one message, when the request is sent, then it asks the owner to decide in the UI and no code is offered.
- [ ] The screen matches the named mock states and passes the accessibility check in both themes.
- [ ] `npm ci` and `npm test` pass.
- [ ] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
