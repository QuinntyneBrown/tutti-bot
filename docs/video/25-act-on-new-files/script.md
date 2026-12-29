# 25 · Act on new files

## Act on new files
What happens if a scan arrives while the bot is offline?

## Choose a folder
Choose Set up on the bot and open Schedule and limits.
Enter a folder path for incoming scans.
Choose Watch folder and Save. Check the saved list.

## Wait for a stable file
The host looks twice, one second apart.
A file still changing can wait for a later check.
Once the file settles, the bot can wake for it.
The host records what it has seen to avoid repeats.

## When a scan seems missing
Files added while the host was off can be found at startup.
A link pointing outside the folder is ignored and logged.
Put the actual file inside the watched folder if appropriate.

## Check one arrival
Try one harmless sample and let the copy finish.
Check for a single wake-up for that file.
