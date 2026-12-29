# 13 · Be remembered by a bot

## A useful preference
You told Scout Ana parks behind the bakery.
Later, you ask where Ana parks.
Will Scout remember the correction?

## Save the conversation first
The Chat screen accepts a message with Send.
The host stores each message right away.
Chat keeps working even if memory indexing is unavailable.

## Wait for extraction
After ten quiet minutes, ExtractionService picks up unread messages.
It asks Tutti for facts, preferences, and decisions.
Similar memories are compared before a change is kept.

## Recall before thinking
Before Scout answers, RecallService searches Scout’s memories.
It adds up to eight relevant memories to the prompt.
Another bot’s memories are filtered out.
The prompt then goes to the AI provider through Tutti.

## Open what Scout kept
Choose Memories in the left navigation.
Choose Correct: Ana parks at the harbour.
The dialog is titled Correct this memory.
Edit the Memory field, then choose Save correction.

## Check the saved result
The old wording becomes Ana parks behind the bakery.
You see Corrected by you beside the preference.
A later message from you can change this correction.

## Recover a failed save
If Save correction fails, the old memory stays in place.
The dialog says Not saved. The memory is unchanged. Try again.
Your draft remains in the Memory field.
Reconnect, then choose Save correction again.

## Follow the correction through the host
It calls PUT /api/bots/{botId}/memories/{memoryId}.
MemoryService checks the bot and saves text with its vector.
SQLite stores the memory; the host publishes a memories change.
The screen refreshes from the updated memory list.

## When local indexing is delayed
The host saves messages while the embedding model is unavailable.
Memories says Recall is incomplete and shows the waiting count.
When the model returns, DeferredIndexer adds the missing vectors.
Until then, Scout may answer without recalled memories.

## Check the outcome
Open Memories and look for Ana parks behind the bakery.
Confirm the Corrected by you badge is present.
Remember, the chat message and stored memory are different things.
