# Tutti Bot

## Rules for this project

- docs/architecture.md is the owner's architecture and wins over other documents. Settle what it leaves open in docs/adr/ with reasons, marked as proposed by an agent. Do not contradict it silently.
- Tutti Bot uses Tutti's existing design system. Never invent a second brand, palette, type scale or component style.
- The Tutti source at ~/projects/tutti (same as https://github.com/QuinntyneBrown/tutti) is read-only: never edit, commit, build in or deploy it. Its client API reference is docs/client-api/.
- Never submit jobs to a live Tutti, use its database or tokens, or touch its service, certificates, hosts file or trust store. Test against the repository's Tutti test double.
- Never send real WhatsApp messages or email, sign up for anything or spend money. Tests use fakes, synthetic data, temporary databases and folders, and free ports, because several jobs run on this computer at once.
- Never install or start Tutti Bot as a service on this computer. Installers are tested with temporary folders and dry runs.
- One type per file in C# and TypeScript. Angular components: a folder each with separate .ts, .html and .scss files. BEM class names on the design tokens. No utility-class frameworks.
- docs/journeys.md holds one table and nothing else: Name | Description | Effort | Completion %.

## Issue tracking

Epics and issues are numbered Markdown files in docs/issues/, created from docs/issues/TEMPLATE.md and listed in docs/issues/README.md, which explains the fields. Browse them with `npm run issues`. Do not use GitHub Issues.
