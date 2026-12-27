# Test scenarios: Save messages and turn them into memories

Design: [README.md](README.md). Levels and shared fixtures are in [testing.md](../../testing.md).

## L2-015: Save every message

| Scenario | AC | Level | Arrange and act | Expected |
| --- | --- | --- | --- | --- |
| TS-015-1 | 1 | I | Send UI and WhatsApp messages and save a reply | Each row has bot, conversation, sender, channel and time |
| TS-015-2 | 2 | I | Make the model unavailable and send | Saved and marked for later indexing |

## L2-016: Extract after a quiet period

| Scenario | AC | Level | Arrange and act | Expected |
| --- | --- | --- | --- | --- |
| TS-016-1 | 1 | I | Add messages; advance 10 minutes, hold the job Running and advance 5 more | Exactly one extraction job over the unprocessed messages |
| TS-016-2 | 2 | I | Add a message every 9 minutes for an hour | No extraction starts |
| TS-016-3 | 3 | I | Restart before the quiet period ends, then advance | Extracted once |
| TS-016-4 | 4 | I | Include untrusted messages and passages; capture the prompt | They are absent |
| TS-016-5 | 5 | I | Fail the job, then let a later attempt succeed | Unprocessed until the success |
| TS-016-6 | 6 | I | Accumulate 60,000 characters | Ordered parts each within budget; every message appears in one part |
| TS-016-7 | 7 | I | Mention a contact, goal, price and job state; script items that restate them | They are read from records and no such memory is stored |

## L2-017: Compare with existing memories

| Scenario | AC | Level | Arrange and act | Expected |
| --- | --- | --- | --- | --- |
| TS-017-1 | 1 | I | Extract an item with no similar memory | Added, with no comparison job |
| TS-017-2 | 2 | I | Script `replace` for a contradicting item | Text replaced; new source and date recorded |
| TS-017-3 | 3 | I | Script `ignore` for a repeat | Nothing changes |
| TS-017-4 | 4 | I | Script a decision naming another bot's ID, then a random ID | Both rejected |
| TS-017-5 | 5 | I | Correct a memory, then contradict it from an older message and from a bot reply | Unchanged |

## L2-018: Store memories with local vectors

| Scenario | AC | Level | Arrange and act | Expected |
| --- | --- | --- | --- | --- |
| TS-018-1 | 1 | I | Store a memory and read the row | Bot ID, text, vector, model name, type, source IDs and both times |
| TS-018-2 | 2 | I | Run indexing with the real model and record all connections | No connection is made |
| TS-018-3 | 3 | I | Change one byte of a copy of the model file; start | Not loaded; indexing reported unavailable |

## L2-064: Failure: embedding model unavailable

| Scenario | AC | Level | Arrange and act | Expected |
| --- | --- | --- | --- | --- |
| TS-064-1 | 1 | I | Remove the model; chat | Messages are saved and replies arrive |
| TS-064-2 | 2 | I | Restore it and run the indexer twice | Every pending message and memory is indexed exactly once |
| TS-064-3 | 3 | E | Open Memories and Chat during the outage | Indexing delayed is shown with the waiting count |
| TS-064-4 | 4 | E | Run the shared viewport check of [testing.md](../../testing.md#viewport-check) on Memories and Chat with the embedding banner | No sideways scroll at 360, 576, 768, 992 and 1200 px; the banner and its count are visible, unclipped and operable |
