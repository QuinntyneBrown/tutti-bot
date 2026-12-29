# 07 · Sign in to Tutti Bot

## The task
You came back to Tutti Bot and need your work again.
Sign in locally, then continue where you stopped.

## Open your workspace
You want to return to Settings after a pause.
In the main navigation, select Settings.
The page title confirms the screen you meant to reach.

## Follow the recovery
A local API request gets a 401 after your session expires.
The app clears its old token and sends you to sign in.
It saves the safe local route in this browser tab.
The sign-in page says You were signed out.

## Ask the host for a link
Use the open command printed when Tutti Bot was installed.
On Windows the host command names TuttiBot.Host.exe.
On macOS, it names TuttiBot.Host.
The host makes a random link that works once for 60 seconds.
Only a hash of that link code is kept in memory.
The command opens the link in your browser.

## Start a new session
The host checks the code and removes it so it cannot be reused.
It stores session and token hashes in the local database.
The browser receives an HttpOnly, same-site session cookie.
The host redirects with a token in the URL fragment.
The app saves that token, then removes it from browser history.

## Return to Settings
The API guard checks the cookie and the token header together.
Angular adds the token header to each API request.
The app takes the saved route from session storage.
It replaces the sign-in address with Settings.
The Settings heading is back, and its data can load.

## Recover a stale link
A link that is more than 60 seconds old is rejected.
A second use is rejected too; neither creates a session.
The page says That link has expired or That link has been used.
Run the host open command again for a fresh link.
If the host is not running, the page explains how to retry.

## Keep the boundary clear
The UI and API listen on this computer's loopback address.
Every API route needs both parts of the session.
Unsafe return addresses are ignored and fall back to Bots.
After 12 hours idle, sign in again to continue.
