# 15 · Decline an action

## The request
A proposed renewal email is waiting for the owner.
Its recipient and full message are visible before any send.
In this example, the request is synthetic.

## Open the details
Choose Approvals in the left navigation.
Select Send an email: Renewal of policy HB-204-118.
Read the recipient, subject, body, reason and expiry.

## Make the decision
When you do not want the email sent, click Decline.
The button briefly reads Declining… while the answer is saved.
The request closes and the list becomes empty.

## The path through the app
The page calls POST /api/approvals/{id}/decline.
ApprovalEndpoints passes the request to ApprovalService.
The service closes the pending request and waiting action together.
It publishes an approvals change so connected pages refresh.

## What stays stopped
The action moves from Waiting to Declined.
Only ActionGate can call a handler, and decline never calls it.
SQLite keeps the decision; the action log records the outcome.
Nothing is sent, and a repeated decline stays harmless.

## A stale tab
A second tab may still show the old request.
If it tries Approve, the host replies conflict: already closed.
The app says Nothing was done, and the handler still has no call.

## If the answer fails
If saving the answer fails, the request remains waiting.
Your answer wasn’t saved. Try again.
The request stays waiting until you retry.
Reconnect, review the request, then try again.

## Check the result
Look for Nothing needs you and the Declined toast.
For this request, confirm the action did not run.
That is the safe finish: a recorded no, with no outside effect.
