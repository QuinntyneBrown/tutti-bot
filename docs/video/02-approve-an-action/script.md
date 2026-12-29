# 02 · Approve an action

## Read before you approve
A bot has prepared an email for your review.
The recipient and amount look plausible at a glance.
You need to see the whole message before it can be sent.

## Open the waiting request
In Tutti Bot, choose Approvals.
Choose the renewal request in the Requests list.
Read Scout, the reason, the expiry and every content field.
The synthetic subject is long, so check its full text.
The body quotes four hundred twelve pounds and sixty pence.

## Check the exact action
The request is an email send, with one recipient and one subject.
Read the complete body, including its final signature.
Choose Approve and send only if those exact details are right.
Choose Decline if you do not want this email sent.

## Follow the approval path
ApprovalsPage reads GET /api/approvals through ApprovalsApi.
The host returns the request and its saved content.
The answer posts its request ID and digest to the host.
SQLite keeps the request, action state and content snapshot.
An approvals change event refreshes the screen.

## Match before running
The host recomputes a digest from the current action.
It checks the content still matches what Scout showed you.
A matching answer moves Waiting to Running once.
ActionGate passes the approved snapshot to the email handler.
A second click cannot run that action a second time.

## Recover changed content
The saved body first says four hundred twelve pounds.
It now says four hundred thirty one pounds and ten pence.
Your old approval no longer matches, so nothing is sent.
The notice says: Nothing was done.
Body changed while you were reading.
Check this new request.
Read the new amount, then decide on the new request.

## Retry a failed answer
If the approval request itself fails, the request stays waiting.
The notice says: Your answer wasn’t saved.
The request is still waiting. Try again.
After the host responds, choose Approve and send again.
The action is not run until the host accepts the matching answer.

## Check the outcome
The page shows an Approved toast after acceptance.
The request leaves the waiting list.
The action log records its decision and final outcome.
This example uses synthetic email content and the Tutti test double.
It does not send a real email or measure a live mail service.
