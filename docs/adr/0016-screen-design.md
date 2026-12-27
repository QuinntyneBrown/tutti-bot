# ADR 0016: Layout and behaviour of the screens

**Status:** Proposed by an agent. The owner has not accepted it.
**Date:** 2026-12-27

## Context

The architecture names an Angular UI and does not say how it is laid out. The requirements list what
the owner must be able to see and do. [ADR 0012](0012-ui-sign-in-and-design-system.md) requires
Tutti's design system. The screens are designed in Magic Patterns and indexed in
[designs.md](../designs.md).

## Decision

1. One sidebar groups the screens under Bots, Work, Knowledge and This computer. Below the desktop
   width it becomes a drawer opened from the top bar. The count of waiting approvals shows in the top
   bar and the sidebar on every screen.
2. Each screen has its own address. A bot's profile, goals, and schedule and limits are tabs of that
   bot.
3. Conditions that affect the whole product (host not answering, Tutti stopped, agent signed out or
   at its limit, WhatsApp disconnected, embedding model unavailable, profile missing) are banners
   under the top bar. One-off events are toasts, which do not move focus.
4. Approvals is a list beside the chosen request, so the exact content is never cut off. Where the
   two stack, choosing a request moves focus to it.
5. Jobs, action log entries and shared records open in a drawer. Creating, editing and every
   destructive step use a dialog that states what will happen.
6. Watched folders are set for each bot on its schedule and limits page. No requirement says where.
7. A toned status uses the inline status, not a tinted badge, and actions in toasts and banners use
   the small link button.
8. Pairing codes, chat bubbles and message previews are compositions of existing pieces. No new
   pattern is added to the design system.

## Reasons

- The sidebar keeps thirteen destinations reachable without a menu on a laptop, which is where the
  product runs.
- A banner lasts as long as its condition, so it cannot be missed the way a toast can.
- Approving is the step where a mistake costs most. A side-by-side view keeps the list, the content
  and the two answers in view, and moving focus on a phone stops a tap from appearing to do nothing.
- Folders belong to a bot, as research times do (L2-006), so they sit with them.
- The tinted badges and the toast action of the design system miss the contrast of L2-066 and the
  target size of L2-065. Using other existing components meets both without new styles.

## Consequences

- The Angular app follows the class names of the designs and keeps layout rules of its own only, with
  no colour, font or type size (L2-043).
- Components from `@tutti/components` that draw a tinted badge or a toast action need the same
  substitution until Tutti's design system changes.
- A change to where something lives starts in the design and in designs.md.
