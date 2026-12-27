# ADR 0013: WhatsApp addressing and email direction

**Status:** Proposed by an agent. The owner has not accepted it.
**Date:** 2026-12-27

## Context

The architecture delivers messages to the UI, WhatsApp or email. It does not say how one WhatsApp number reaches several bots, or whether email comes in. The project brief says the owner talks to bots by email; the architecture describes no incoming email.

## Decision

- One owner number. A message that starts with a bot's name and a colon goes to that bot; otherwise it goes to the default bot. Replies start with the bot's name.
- Messages from any other number are dropped and counted, without storing their text.
- Email is outbound only in the MVP, over SMTP with TLS: notices to the owner and approved `email.send` actions. Approvals are decided in the UI or on WhatsApp.
- The owner pairs WhatsApp by scanning a code shown in the UI. The sidecar's sign-in state is encrypted with a key in the credential store.

## Reasons

The architecture takes precedence over the brief. Incoming email would add an untrusted channel that the architecture does not protect.

## Consequences

The brief's statement about talking by email is not met until the owner asks for incoming email. Baileys is an unofficial WhatsApp client; WhatsApp can change its protocol or restrict the account. Tests use a fake and never connect.
