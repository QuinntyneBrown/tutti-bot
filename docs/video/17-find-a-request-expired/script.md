# 17 · Find a request expired

## The request
You asked Scout to prepare an email.
In Approvals, select the renewal request.
Read the recipient, subject, body and reason.
The synthetic message is still waiting.
Its deadline is shown beside Expires.
Approve and Decline are available before then.

## The deadline passes
The default lifetime is twenty-four hours.
The owner can set it from one to one hundred sixty-eight hours.
Every minute, the host checks pending requests.
At the deadline, it closes the request as Expired.
The linked action also becomes Expired.
The email handler does not run.

## Find the request
Return to Approvals after the deadline.
Choose the renewal row marked Expired.
The detail says it was not answered in time.
It says nothing ran and it cannot be approved.
The full synthetic email remains available to read.
The Expired state replaces both answer buttons.

## A stale tab
Now switch to a tab that missed the update.
It may still show Approve for a moment.
Clicking it sends the request ID and digest.

## The host checks again
The host checks the deadline again before acting.
It returns conflict, with the expired request.
The page says Nothing was done.
No email handler ran, even in the stale tab.

## Read the result
The expired detail and notice stay on screen.
Nothing was done appears in a toast too.
The stale tab loses both answer buttons.
A reload keeps the same expired request.

## What the host records
At startup, expiry runs before the host listens.
While running, a background service checks each minute.
Approve and Decline also check the deadline themselves.
SQLite closes the pending approval and waiting action together.
An approvals event asks connected pages to refresh.
Recent expired requests remain visible for seven days.

## Continue safely
Do not keep clicking Approve in the stale tab.
If the email is still needed, ask Scout for a new request.
Read the new content and deadline from the start.
The expired request itself cannot send later.
The test double confirms no action was executed.

## Check the result
Select the old request and find its Expired label.
Confirm the notice says nothing ran.
Confirm Approve and Decline are absent.
Reload the page and check the expired row remains.
That is the safe end of this request.
