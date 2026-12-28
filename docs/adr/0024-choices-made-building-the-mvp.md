# ADR 0024: Choices made building the MVP

**Status:** Proposed by an agent. The owner has not accepted it.
**Date:** 2026-12-28

## Context

Building the issues from 089 on met points that the architecture, designs and mocks leave open. Each is settled
here with its reason. None changes the architecture.

## Decision

| # | Choice | Reason |
| --- | --- | --- |
| 1 | An address and token are kept only after Tutti has accepted them. A blank token uses the stored one, and only for the address it was checked with. | A wrong value would replace a working one, and a token must not go to another server. |
| 2 | A rejected token closes every call to Tutti, also after a restart, until the owner connects again. `Retry-After` closes every call for that long. | `L2-027` forbids a retry loop, and Tutti locks an address out after ten failed sign-ins. |
| 3 | Setup says "Checked with the first job" for a profile that no job has needed yet. A profile is missing while a job waits with `missing-capabilities` and available once a job of its kind has run. | Tutti's client API does not list profiles, and a trial job before the data statement would break `L2-053`. |
| 4 | The first sign-in, while no Tutti address is stored, opens setup. | Nothing else works before it. |
| 5 | The Edit goal dialog has "Place in the list" and "Delete…". | `L2-003` lets the owner order goals, and no mock shows a control for it. A field needs no new pattern and works with a keyboard and on a phone. |
| 6 | A comparison can add, replace or ignore, never delete. A replaced memory keeps its earlier texts and all its sources, which go with it when it is deleted. | Architecture section 6 names those three. One wrong answer of a model must not erase what the owner said, and a deletion must also cover the message that the first text came from (`L2-022`). |
| 7 | Approvals lists expired requests for 7 days, below those that wait. | `L2-037` lets the owner see what expired; a week covers an absence and keeps the list short. The action log keeps them all. |
| 8 | The banner for a stopped Tutti shows how many jobs are kept, and not the seconds to the next try as the mock does. It shows only while work waits. | `L2-058` tells the owner once for an outage. A text that changes at each try would be read out again each time, and the wait is at most 5 minutes. |
| 9 | Approvals lists actions with an unclear outcome for 7 days, after those that wait, until the owner tries them again. It shows when each was tried, not when its approval would have expired. | `L2-038` gives the owner the choice, also for a send that the policy let run without asking. The approval was used, so its expiry says nothing. |
| 10 | A bot's prompt lists what it watches, with the amount, currency and time of the last price, as the host's own text. The address of the page stays out, and a research time leaves out the prices. A price counts only for an item that the research named. | A number, a three-letter code and a time cannot hold instructions. Marking them as outside text would make each later action of a bot that watches prices ask first. |
| 11 | A life event can come again every year. Only its first date is kept, and 29 February counts as 28 February in a year without it. | Birthdays and renewals return, a check-up does not, and a moved date would lose the year. |
| 12 | A bot that writes a record cannot choose who follows it up: that is the default bot until the owner chooses. The host says where a record came from, and takes an address from a bot only when what woke the bot holds it. | `L2-023` names the default bot, and a bot must not wake others or invent a source. |
| 13 | The follow-up check also reports the bot's active goals. A yearly event is reported as many days before each time as before the first. | `L2-005` speaks of any follow-up date, and a goal's date did nothing until now. |

## Consequences

A profile removed from Tutti shows as available until the next job needs it.
