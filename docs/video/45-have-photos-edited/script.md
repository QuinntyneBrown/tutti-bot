# 45 · Have photos edited

## Have photos edited
How do you get a square crop and keep the original safe?

## Ask for a separate file
In chat, ask your bot to crop the cat photo to a square.
Ask for a new file with a distinct name.
The bot can only use inputs in folders it watches.

## Before the edit
The action gate checks whether you need to approve.
At execution, the host checks the file location again.
If you moved the photo outside the watched folder,
put a copy back in scope and make a fresh request.

## What reaches the job
The host records a fingerprint of the original.
It gives the local job the path to a staged copy.
The original path stays out of the job prompt.

## Check both files
When the job finishes, the host checks the original again.
It also looks for new files in the staging directory.
A successful run can still produce no new files.

## Two results in one notice
In the host test, another write changes the original.
The chat notice names both the crop and the changed input.
That warning tells you the contents changed.
It cannot tell you who made the change.

## Check the original
Before sharing the crop, read the whole notice.
If you see a warning, compare the original with a backup.
