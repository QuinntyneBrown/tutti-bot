# ADR 0023: Choices the delivery plan makes

**Status:** Proposed by an agent. The owner has not accepted it.
**Date:** 2026-12-27

## Context

Planning the [delivery](../issues/implementation-plan.md) compared the requirements with the detailed designs,
the mocks and the design system. A few points did not agree or had no control. None changes the architecture,
and no design system component is added.

## Decision

| # | Choice | Reason |
| --- | --- | --- |
| 1 | An unconfirmed goal has a "Confirm goal" action on the Goals screen. Entities and life events are confirmed in their drawers, like contacts. | `L2-009` and `L2-023` keep the mark until the owner confirms, and only contacts had a control. |
| 2 | An entity has a drawer with Edit and Delete. | `L2-023` lets the owner edit and delete entities, and no state opened one. |
| 3 | "Watch something" offers Hourly, Daily or Weekly and an optional target price. | The watchlist design and the schema hold those three intervals and a target; the mock asked for days. |
| 4 | The default bot is chosen on Settings and the owner number on Channels. | Follow-ups need a default bot without WhatsApp (`L2-023`), so the choice does not belong to a channel. The first bot is the default. |
| 5 | Deleting the default bot while others exist opens a dialog that sends the owner to Settings. | The bots design refuses that deletion; the owner needs to see why. |
| 6 | The containment check names the CLI and needs all four boxes. | The containment design records the CLI, and a pass with nothing ticked records nothing. |
| 7 | The stalled-job thresholds are limits of a bot, beside the check timer. | The limits screen draws them there. |
| 8 | Work is planned in patches of at most 24 KiB. Early items add seams (one class for each action kind, check, prompt section and chat part) so that later items add files and do not edit shared ones. | Several jobs deliver at once; items that edit one file must run one after another. |
| 9 | An item's patch changes the status in its own issue file only. The integrator ticks the epic's list. | Ticks on neighbouring lines of one epic file would collide. |

## Consequences

The Magic Patterns file lacks the states of rows 1, 2, 3, 5 and 6 until someone adds them. The mocks hold them.
