# 12 · Get research at set times

## Introduction
A quiet schedule turns a date on the clock into useful work.

## Start with the question
Scout should check public price changes at eight each morning.
A quiet bot needs a scheduled change to wake it.

## Open the schedule
From Bots, choose Scout, then Set up.
Choose Schedule and limits.
The Research times card uses the computer’s local time.

## Add a daily time
Under New research time, enter 08:00.
Choose Add time, then choose Save.
The row shows 08:00 and Every day after the save succeeds.

## Follow the save through the host
The page sends PUT to the bot’s research-times endpoint.
The endpoint checks the bot and parses each time as HH:mm.
SQLite replaces that bot’s saved times in a transaction.

## Let the clock raise one wake-up
ResearchScheduler checks active bots every fifteen seconds.
ResearchTimeCheck compares local due times with its saved marker.
CheckRunner saves the wake-up and marker together.
If three times passed while stopped, one wake-up covers them.

## See the report
BotRunner builds a prompt; the model may propose research.run.
The host sends a restricted research job to Tutti.
When the job ends, the result wakes Scout to report in chat.

## Know the safety boundary
Research is not sent until the owner records the profile check.
Web content stays marked as untrusted data.
The configured research profile still needs an owner check in Tutti.

## Recover a rejected save
If Save fails, the old times still apply.
The draft stays on screen; choose Save again after reconnecting.
If the time is already listed, remove it or enter a different time.

## Check the outcome
Reopen Schedule and limits and confirm the saved row remains.
After the scheduled run, look for Scout’s report in chat.
