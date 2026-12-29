# 16 · Approve changed content again

## The changed-content rule
A new version needs a new decision from you.

## The exact request
Approvals lists two synthetic email requests.
Choose First and read the full message.
Click Approve; it shows Approved, and one request remains.

## The second request
Now the remaining request is named Second.
The body names policy HB-204-118.
It quotes four hundred twelve pounds and sixty pence.
Review recipient, subject, body, reason and expiry.
Click Approve only after checking the complete message.
The page sends the request ID and its content digest.

## Content changed
While Mira was reading, the saved body changed.
It now says four hundred thirty-one pounds and ten pence.
The host recalculates the digest before allowing the action to run.
The old approval no longer matches.
The email handler is not called.

## Review the new request
The response says, Nothing was done. The body changed.
Check this new request.
The page opens the replacement request.
Its complete updated body is visible.
Read it again, then click Approve for this version.
The test confirms each approved version runs once.

## The records behind the screen
ApprovalService compares the shown digest with current content.
A mismatch marks the old request Superseded.
It saves a fresh Pending request.
The action stays Waiting; an approvals event refreshes the page.
SQLite keeps both records through a host restart.

## When the answer cannot be saved
If the answer request fails, the action stays Waiting.
Nothing runs.
The page says, Your answer wasn’t saved.
The request is still waiting. Try again.
Reconnect, check the request, then retry Approve.
The host checks the digest again before running.

## Check before finishing
Confirm the updated body is the one you meant to approve.
Then look for the Approved result and action log entry.
A changed message needs its own fresh review.

## The final check
The second approval is for the updated message you reviewed.
Check the action log to confirm its outcome.