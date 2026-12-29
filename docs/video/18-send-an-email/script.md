# 18 · Send an email

## Start with the message
A renewal is ready, but the quote changed after it was drafted.
Before anything leaves the laptop, check the exact message.
This walkthrough uses invented names and a local test double.

## Read the request
Open Approvals and choose the renewal request.
Read Bot, Why, Expires, To, Subject, Body and Attachments.
If the amount or quote is wrong, choose Decline.

## Follow the proposal
The bot proposes email.send with one address and plain text.
ActionGate checks the fields, watched folder and saved policy.
Email defaults to Ask, so the action becomes Waiting.

## See what approval means
The host saves a copy of each attachment with the action.
It stores an approval digest for the content shown on screen.
The page receives an approvals change and refreshes the request.

## Approve this copy
Choose Approve and send only after every field matches.
The page posts the request ID and its digest to the host.
The host recomputes the digest before changing Waiting to Running.

## The host sends once
EmailSendHandler passes the approved snapshot to OutsideActions.
The host records an open attempt, then SmtpMailSender sends it.
The mail server reply closes the attempt and updates the action log.

## Recover with evidence
If the connection is refused, the request fails as not sent.
Fix the saved mail account in Channels, then ask for a new email.
If delivery is unclear, do not retry until you check the mailbox.

## Check the result
Approvals shows an unclear outcome and offers Try again.
That makes a new request; read it and approve it separately.
Check Action Log for email.send and Done before you close.
