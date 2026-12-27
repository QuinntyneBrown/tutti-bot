# Watch items and recheck them when due

## Overview

A watchlist holds what a bot keeps an eye on, such as the price of a camera. Its values are exact records.

**watch item** — thing a bot rechecks, with a description, optional web address, interval and next check time

**price reading** — amount, currency, time read and source

The test scenarios for every acceptance criterion are in [tests.md](tests.md).

## Description

**Domain.** `WatchItem` holds `Description`, `Url` (`https` or `http`, optional), `Interval` (`hourly`, `daily`,
`weekly`), `NextCheckAt`, `TargetPrice` and `Untrusted`. `PriceReading` is append-only. `watchlist.add` and
`watchlist.update` validate every value and add nothing when one is wrong.

**Due items.** `WatchItemCheck` reports an item with `NextCheckAt <= now`, moves it forward by whole intervals
to the first time after now, in the wake-up's transaction. Two or more missed intervals give one check.

**Prices.** A research result with `price { amount, currency }` for a watch item becomes a `PriceReading` with
the page address and read time, never a memory. The wake-up that sees it is tainted. The list shows the latest
price with its source and time, and the history in a drawer. An unconfirmed item from web text is marked and is
left out of research-time prompts.

## Requirements

| L2 ID | Refines (L1) | Requirement |
|-------|--------------|-------------|
| `L2-026` | `L1-007` | Each bot must have a watchlist whose items have a description, an optional web address, a recheck interval, a next check time and exact values such as prices. |

## Diagrams

### System context

Research reads the page; the reading returns to the bot as data.

![System context — Watch items and recheck them when due](diagrams/c4-context.png)

### Containers

Items and readings are rows of one bot.

![Containers — Watch items and recheck them when due](diagrams/c4-container.png)

### Components

The due check and the research result are the two writers besides the owner.

![Components — Watch items and recheck them when due](diagrams/c4-component.png)

### Class structure

Each reading keeps where and when it was read.

![Class structure — Watch items and recheck them when due](diagrams/class-structure.png)

### Behaviour — recheck a due item

The next time moves ahead once, however many intervals were missed.

![Behaviour — recheck a due item — Watch items and recheck them when due](diagrams/sequence-recheck.png)
