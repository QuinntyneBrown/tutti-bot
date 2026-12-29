# 03 · Check how work is going

## A saved answer, right in chat
One job is waiting, and you need its status.
This quick check reads the state Tutti Bot already saved.

## A quick check in chat
The report is ready, but one job is waiting.
You want its status, not another round of guesses.
Open Bots, choose Mira, and open her chat.
Click How’s it going? above the conversation.
Or type “How’s it going?” and click Send.
Both routes ask the host for a saved progress report.

## Read the answer
Here, research is running for two minutes.
The quote comparison is queued for a free computer.
The renewal email is blocked, waiting for your approval.
The record update succeeded, and photo editing failed.
Each row pairs a title and detail with a status label.
Those example names and outcomes are synthetic.

## Follow the request
The button calls ChatApi, which posts to the bot’s progress route.
ProgressEndpoints checks the bot and calls ProgressReport.
ProgressReport reads saved actions and engine requests.
SqliteProgressStore supplies their latest saved states.
The host saves the answer as a chat message and publishes a change.
The chat shows the list; no model call or Tutti job is added.

## Know what the snapshot covers
Waiting actions show that approval is needed.
Queued work can include Tutti’s waiting reason.
Running work shows elapsed time as of the latest read.
Completed and failed actions keep their recorded outcome.
Unfinished work stays listed until it ends.
Finished items can appear for twenty-four hours.
The host includes at most twenty items in one answer.
It is a snapshot, not a live-updating job monitor.

## When Tutti is stopped
The local host can still answer from the states it saved.
The list says Tutti isn’t answering and gives its last-read time.
Running time ends at that read, so it cannot overstate progress.
When Tutti returns, ask again to read current states.

## Retry a failed read
If the local progress request fails, the page says:
The progress wasn’t read. Try again.
Click How’s it going? once more after the host responds.
The answer is saved only when that request succeeds.

## Check before you follow up
Use title, state and reason to choose what needs attention.
Remember that the report is capped and may be a few moments old.
This walkthrough uses synthetic work and the Tutti test double.
