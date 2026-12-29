# 01 · Ask a bot for work

## Start with a task
You have a question worth checking.
You want a bot to take it from chat.

## Send the request
Open Bots. Choose New bot. Enter Scout and a purpose.
Choose Create bot, then Chat with Scout.
In Message to Scout, type: Is the test camera cheaper?
Choose Send. Your message appears in the conversation.

## Follow the handoff
ChatPage sends text to ChatApi, then POST /api/bots/id/messages.
ChatEndpoints passes it to ReceiveMessage.
SqliteChatStore writes message and wake-up in one transaction.
After commit, WakeQueue signals BotRunner to start the bot.

## See the reply
The runner follows the saved wake-up. Scout's answer is stored.
A messages event refreshes the chat without reloading.
The conversation remains after a host restart.

## Recover when sending fails
If a Send request errors, the UI says: Not sent.
Your text returns to the composer, with newer typing after it.
Choose Send again after the host responds.
When the host is offline, Send is disabled.

## When Scout is paused
A message is saved, but no reply follows while Scout is paused.
The chat explains why. Open Bots and choose Resume Scout.
The conversation stays; resuming lets Scout continue later.

## Check the result
Find your question and Scout's reply in Chat with Scout.
Reload the page or restart the host; both messages remain.
