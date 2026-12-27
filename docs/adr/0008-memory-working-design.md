# ADR 0008: Defaults for the working memory design

**Status:** Proposed by an agent. The owner has not accepted it.
**Date:** 2026-12-27

## Context

Architecture section 6 is a working design until research is done. It gives no numbers and does not say what deletion does to the source messages.

## Decision

- A conversation is quiet after 10 minutes without a message.
- Comparison looks at the 5 most similar memories of the same bot. Recall returns at most 8 above a similarity floor that is configurable and tuned by test.
- Extraction reads messages from the owner and the bot. Text from the web, files or other senders is not extracted.
- A memory the owner corrected is replaced only by a later statement from the owner.
- Deleting a memory erases its text and vector. The host keeps the IDs of its source messages, without content, so those messages are not extracted again and are left out of later prompts.

## Reasons

Without the last rule a deleted fact would return at the next extraction or through recent chat history.

## Consequences

The source message stays in the chat until the owner deletes it. Copies of a prompt already sent remain in Tutti's job history and with the AI provider. The UI says so before the owner confirms.
