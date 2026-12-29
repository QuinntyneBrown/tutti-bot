# Privacy

Tutti Bot stores its data on your computer, but your bots think through an AI provider.

## What stays on your computer

- The web app and its API, which listen on loopback only and need a signed-in session.
- The database, `tutti-bot.db`, in the [data folder](setup.md#data-folder-and-port). It holds your bots, goals,
  messages, memories and memory vectors. It is **not encrypted**. On macOS, only you can read the data folder.
  On Windows, it relies on the permissions of your user profile.
- The embedding model that makes memory vectors.
- The Tutti token and other secrets, in Windows Credential Manager or macOS Keychain.

An installed copy on macOS also writes the host's output to `launchd.log` in the data folder.

## What goes to the AI provider

Bots think through agent CLIs that Tutti runs, so **every prompt goes to the AI provider of that CLI**.

| Job | What the prompt can contain |
| --- | --- |
| Reply or other thinking | The bot's name, purpose, standing instructions and goals, your message, recent messages, recalled memories and what changed |
| Memory | Messages from a chat, then new items next to similar memories |
| Research | The research question and related watchlist fields |

A model writes the research question, so it can contain personal information. A thinking prompt is at most
24,000 characters. Tutti also keeps prompts and answers in its job history.

Thinking and memory jobs are marked `localOnly`, so Tutti runs them on this computer. That doesn't keep the
prompt from the provider. Research jobs aren't marked this way, so Tutti can run them on another computer in
your Tutti network.

## Other services

- **Web research** reads the web through the agent CLI. Search queries and web addresses can carry text from the
  prompt. See [known security limits](../SECURITY.md#known-limits).
- **WhatsApp** uses a linked device when you pair your phone in **Channels**. Messages pass through
  WhatsApp and can become part of a bot's conversation.
- **Email** uses the mail server you configure in **Channels** to send notices, test messages and
  approved emails. Tutti Bot doesn't read your inbox.

## Delete your data

In **Memories**, you can correct or delete a memory. Deleting it leaves the original chat message in
place. Deleting a bot keeps shared records and redacted log entries.

To remove the entire local database, stop Tutti Bot and delete the [data folder](setup.md#data-folder-and-port).
This affects every bot in that folder.

This doesn't remove:

- Secrets in the credential store, under names that start with `TuttiBot/`.
- Jobs in Tutti's history.
- Anything your AI provider keeps.
- Messages already delivered through WhatsApp or email.
