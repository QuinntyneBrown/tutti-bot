# 04 · Get a job's result

## The work is finished
Your research job has finished, but where is its answer?
Follow one synthetic request from Tutti back to your chat.

## Open the Jobs list
Open Jobs in the app navigation.
Choose Done to see work that has ended.
Find Research: What does it cost? and open that row.
Check the Succeeded status and the job details.

## Get the answer in chat
After handling the result, a Job succeeded notice appears.
Choose Open chat in that notice to see the owner's answer.
In this synthetic example, it says It costs 99 EUR today.
The reply returns to the chat that started the research.

## Trace the completion
The bot host sent the research request to Tutti's jobs API.
Tutti gave the request a job ID and later reported its result.
An event stream or signed callback can report that ending.
The host also reads unfinished jobs when it starts again.

## Save, handle, and wake once
JobUpdates saves the ended state and result in SQLite.
The dispatcher hands the result to its research handler.
After handling, it marks the request handled.
Then it raises a job-ended check for the bot.

## The bot writes back
The check saves one wake-up before signaling WakeQueue.
BotRunner reads the result and asks the model what to tell you.
ActionGate checks the proposed reply, then the host posts it.
The chat shows the answer and the job notice offers Open chat.

## If the host was stopped
Suppose Tutti finishes while the local host is stopped.
The result stays with the job at Tutti until the host returns.
On start, the follower reads the unfinished job and its result.
Saved handling and wake-up stages let the reply continue once.

## If the answer cannot be used
If a job fails, the bot reports Tutti's reason in your chat.
A succeeded answer that fails its schema gets one retry.
If the retry also fails, no proposed action runs.
The host reports the failure instead of inventing a result.

## If the details drawer fails
If a job detail request fails, the drawer says it did not load.
It also says nothing was changed.
Choose Try again after the host is available.
For a failed job, read its reason; a retry is not automatic here.

## Know what the Jobs page keeps
Open the Done tab and inspect the job's status and timing.
The host may already have used and erased the raw answer.
Read the bot's reply in chat for the handled result.
Research content from outside is marked untrusted in that reply.

## Check before asking again
Match the research title, Succeeded status, and chat reply.
If the host restarted, check that the answer appears only once.
This walkthrough uses synthetic data and the repository test double.
