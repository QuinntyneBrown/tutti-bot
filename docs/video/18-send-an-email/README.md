# 18 · Send an email

For Tutti Bot owners reviewing an email action before it leaves the host. This corrected walkthrough follows one synthetic renewal from the Approvals screen through the gate, digest check, saved attachment, SMTP attempt, failure states and Action Log. It describes shipped behavior as checked against the implementation and tests. No email is sent by this film.

[Watch](18-send-an-email.mp4) · [Audio](18-send-an-email.mp3) · [Slides](slides.html) · [Transcript](script.md) · [Run sheet](run-sheet.md)

## Outcome

You can inspect the complete proposal, approve only the content bound to its digest, and distinguish a confirmed refusal from an uncertain send before taking the next step.

## Learning objectives

- Find the exact fields and buttons on **Approvals**.
- Explain how ActionGate moves an email from Proposed to Waiting.
- Trace `POST /api/approvals/{id}/approve` through the digest check.
- Describe the host-only SMTP path and the durable outside attempt.
- Recover safely from a refused connection or unclear outcome.

## Key questions

| Question | What a strong answer includes |
|---|---|
| What should I check? | Bot, Why, Expires, To, Subject, Body, and Attachments. |
| What does Approve and send authorize? | The exact saved content represented by the displayed digest. |
| Who sends the message? | The host's EmailSendHandler and SmtpMailSender, not a Tutti job. |
| What if the result is uncertain? | No automatic repeat; verify delivery, then make a separately approved retry request. |

## Code and assets on screen

| File | What to show |
|---|---|
| `docs/detailed-designs/actions/gate-and-approve/README.md` | Ask policy, exact-content digest, attachment snapshot, UI facts and action log. |
| `src/TuttiBot.Application/Actions/ActionGate.cs` | Validation, policy decision and approved snapshot passed to the handler. |
| `src/TuttiBot.Application/Actions/ApprovalService.cs` | Expiry and digest checks before the Waiting-to-Running transition. |
| `src/TuttiBot.Application/Email/EmailSendHandler.cs` | Builds the message from approved values and saved files. |
| `src/TuttiBot.Application/Actions/OutsideActions.cs` | Open attempt, one call, and Done, Failed or Unclear result. |
| `src/TuttiBot.Host/Features/Approvals/ApprovalEndpoints.cs` | GET and approve/decline routes. |
| `src/tutti-bot-web/projects/app/src/app/features/approvals/approval-detail/approval-detail.html` | Exact field labels and answer controls. |
| `tests/TuttiBot.Host.Tests/EmailSendTests.cs` | Synthetic SMTP proof for exact recipient, body and attachment bytes; refused-connection recovery. |
| `tests/e2e/journeys/approve.spec.ts` | Approvals interaction, one execution, and failed-answer recovery. |
| `tests/e2e/journeys/unclear.spec.ts` | Unclear result and deliberate retry behavior. |

## Demonstration

Select **Approvals**, open the synthetic renewal, and compare **Bot**, **Why**, **Expires**, **To**, **Subject**, **Body**, and **Attachments** to the intended email. If any field is wrong, select **Decline**. Otherwise select **Approve and send** once. The host checks the digest and sends the saved snapshot through the configured mail account. For a refused connection, fix the account under **Channels** and request the email again. For an unclear outcome, first check the mailbox; the host does not send it again on its own. **Try again** creates a new waiting request that must be reviewed and approved.

## Recovery and limits

A refused connection produces a known not-sent failure and a reason. A timeout, connection loss after handoff, or restart with an open attempt produces **Failed: outcome unclear**; the email may or may not have arrived. Neither state is automatically retried. `Try again` deliberately creates a new action and approval request. The UI can detect changed content and replace the request; never treat an old screen as authorization for new content. The film does not demonstrate a real mailbox or claim delivery beyond the fake SMTP acceptance in the Host test.

## Run sheet

See [run-sheet.md](run-sheet.md) for shot timing and frames.

## References

- [Issue 263: Verify send an email journey](../../../docs/issues/263-verify-send-an-email.md)
- [Gate and approve detailed design](../../../docs/detailed-designs/actions/gate-and-approve/README.md)
- [Execute actions detailed design](../../../docs/detailed-designs/actions/execute-actions/README.md)
- [Architecture](../../../docs/architecture.md)
- [EmailSendTests](../../../tests/TuttiBot.Host.Tests/EmailSendTests.cs)
- [Approve journey](../../../tests/e2e/journeys/approve.spec.ts)
- [Unclear journey](../../../tests/e2e/journeys/unclear.spec.ts)
