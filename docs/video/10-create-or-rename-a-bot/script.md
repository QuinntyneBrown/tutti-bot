# 10 · Create or rename a bot

## Start with the task
You need a bot for sorting synthetic travel notes.
Create it as Atlas, then change its name to Wayfinder.

## Create the bot
On Bots, choose New bot.
In Name, enter Atlas.
In Purpose, enter Sort synthetic travel notes.
Choose Create bot.
Atlas appears in the Bots list with Active status.
Its default policy and limits are applied.

## Follow the save
The dialog sends the name and purpose to the local host.
The host checks the fields and writes the bot to SQLite.
It publishes a bots change so the list can refresh.
Only the host writes the database.

## Keep the same bot
Rename updates this bot's existing identifier.
Its purpose, settings and private data stay with it.
The name changes in the profile and bot list.

## Rename from the profile
On Atlas, choose Set up.
In Name, replace Atlas with Wayfinder.
Keep the purpose, then choose Save.
The profile heading and Bots list now say Wayfinder.
The bot keeps its identity, purpose and private data.

## Recover a duplicate name
Try Finch, when another bot is already named Finch.
Names ignore case, so FINCH is a duplicate too.
The host rejects the whole save and names the fix.
Choose a different name; your other text stays in place.

## Recover a failed save
If the host fails to save, the profile says Not saved.
Your text is still here. Try again.
Check the name and purpose, then press Save again.
A missing bot instead offers All bots to return.

## Know the field limits
Names must contain one to sixty characters.
Purpose must contain one to two thousand characters.
The host checks again even when the form already did.

## Check the result
Reload the profile and confirm Wayfinder remains.
The create and rename screens work across tested widths.
The bot cannot rename itself; only the owner edits its profile.
