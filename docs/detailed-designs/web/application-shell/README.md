# Build the web application on the design system

## Overview

`tutti-bot-web` is an Angular application served by the host. It gives the owner a screen for each area, in
Tutti's design system, usable at every width and by keyboard. Its screens and states are designed in the file
that [designs.md](../../../designs.md) indexes.

**shell** — frame around every screen: sidebar, top bar, banners and toasts

**page object** — Playwright class that names the controls of one screen

The test scenarios for every acceptance criterion are in [tests.md](tests.md).

## Description

**Workspace.** `src/tutti-bot-web/projects/app` holds the application; `projects/components` is the copied
`@tutti/components` library. The app uses standalone, zoneless components with signals, one folder each with
`.ts`, `.html` and `.scss` files, BEM class names, and layout rules only. It declares no colour, font or type
size; `check-app-styles.mjs` fails one.

| Route | Component | Notes |
| --- | --- | --- |
| `/sign-in`, `/setup` | `SignInPage`, `SetupPage` | no shell |
| `/bots`, `/bots/:botId/profile`, `goals`, `limits` | `BotsPage`, `BotProfilePage`, `GoalsPage`, `LimitsPage` | tabs of one bot |
| `/bots/:botId/chat`, `/meetings`, `/meetings/:id` | `ChatPage`, `MeetingsPage`, `MeetingPage` | |
| `/approvals`, `/approvals/:id` | `ApprovalsPage` | list beside detail |
| `/jobs`, `/log` | `JobsPage`, `ActionLogPage` | drawers |
| `/bots/:botId/memories`, `watchlist`, `/records/:kind` | `MemoriesPage`, `WatchlistPage`, `RecordsPage` | |
| `/channels`, `/policy`, `/settings`, `/health` | pages of the same names | |

**Data.** One typed API client for each area. `resource` loads a page; `EventStream` reads `GET /api/events`
with `fetch` and refreshes what changed. `HostConnection` marks the host unreachable when the stream is silent
for 10 s (the host sends a heartbeat every 5 s), shows the banner, disables changes and reconnects.

**States.** Each page renders loading (`Skeleton`), empty (`EmptyState`), error with retry (`Alert`) and
content. `ApprovalBadge` in the top bar and sidebar shows the count of open requests and links to them.
System conditions are banners; single events are toasts that do not move focus.

**Theme.** `ThemeService` of the library follows the system preference, dark when none, and saves a choice.
The shell shows the lockup "tutti bot" with the accessible name "Tutti Bot"
([ADR 0005](../../../adr/0005-product-name-in-the-brand-lockup.md)).

**Responsive.** Breakpoints 576, 768, 992 and 1200 px. Below 992 px the sidebar is a drawer. Two-panel screens
stack below 992 px and keep both panels from 992 px. Tables scroll inside their own region or become lists.

**Accessibility.** Dialogs use the library's `Dialog`, which traps and returns focus. Targets are at least
24 by 24 px. Status shows text with colour. Errors are linked by `aria-describedby` and announced. New replies,
requests and failures go to one polite live region. Reduced motion removes transitions. Tinted badges and toast
action buttons of the library miss contrast or target size, so
[ADR 0016](../../../adr/0016-screen-design.md) substitutes the inline status and the small link button.

**Performance.** Routes are lazy. Lists page at 50 and the chat loads the newest page first.

## Requirements

| L2 ID | Refines (L1) | Requirement |
|-------|--------------|-------------|
| `L2-041` | `L1-010` | The Angular UI must give the owner screens for bots, chat, work, approvals, action log, memories, shared records, meetings, watchlists and settings. |
| `L2-042` | `L1-010` | The UI must show each request with the bot, kind, reason, full exact content and expiry, with Approve and Decline. |
| `L2-043` | `L1-010` | The UI must use Tutti's design system and add no second brand, palette, type scale or component style. |
| `L2-044` | `L1-010` | Every screen must work from 320 to 2560 px wide, following the design system's breakpoints of 576, 768, 992 and 1200 px. |
| `L2-065` | `L1-015` | Every control must work by keyboard with a visible focus indicator. |
| `L2-066` | `L1-015` | The UI must meet the contrast, colour, reflow and motion commitments of WCAG 2.2 AA. |
| `L2-067` | `L1-015` | Assistive technology must be able to identify every control and learn of changes. |
| `L2-069` | `L1-016` | The UI must respond quickly with large histories. |

## Diagrams

### System context

The browser on the laptop is the only client.

![System context — Build the web application on the design system](diagrams/c4-context.png)

### Containers

The host serves the built files and the API from one origin.

![Containers — Build the web application on the design system](diagrams/c4-container.png)

### Components

The shell owns everything that appears on more than one screen.

![Components — Build the web application on the design system](diagrams/c4-component.png)

### Class structure

Services hold signals that the components read.

![Class structure — Build the web application on the design system](diagrams/class-structure.png)

### Behaviour — open a screen and follow changes

A screen shows loading, then content, and updates from events.

![Behaviour — open a screen and follow changes — Build the web application on the design system](diagrams/sequence-load.png)

### Behaviour — decide on the approval screen

A changed content replaces the request without running it.

![Behaviour — decide on the approval screen — Build the web application on the design system](diagrams/sequence-approval.png)
