# Test scenarios: Recall, view, correct and delete memories

Design: [README.md](README.md). Levels and shared fixtures are in [testing.md](../../testing.md).

## L2-019: Recall before the model is called

| Scenario | AC | Level | Arrange and act | Expected |
| --- | --- | --- | --- | --- |
| TS-019-1 | 1 | I | Seed 12 relevant memories; capture the prompt | At most 8, most similar first |
| TS-019-2 | 2 | I | Seed only memories below the floor | None is included |
| TS-019-3 | 3 | I | Make the model unavailable and run a step | The step runs without memories; the UI shows recall unavailable |

## L2-020: One bot cannot recall another's memories

| Scenario | AC | Level | Arrange and act | Expected |
| --- | --- | --- | --- | --- |
| TS-020-1 | 1 | I | Give bots A and B near-identical memories; A recalls | Only A's |
| TS-020-2 | 2 | I | Script A's answer with B's bot ID and memory IDs | Nothing of B's is read or changed |
| TS-020-3 | 3 | A | Reflect over `MemoryService` and its callers | No recall method takes a bare ID from model output or a body |
| TS-020-4 | 4 | I | Request A's memory route with B's memory ID | 404 |

## L2-021: View and correct memories

| Scenario | AC | Level | Arrange and act | Expected |
| --- | --- | --- | --- | --- |
| TS-021-1 | 1 | E | Open Memories with 60 rows | Each shows text, type, source and both times; 50 on the first page |
| TS-021-2 | 2 | I | Correct a memory | Recall returns the new text; vector changed; marked owner-corrected |
| TS-021-3 | 3 | I | Correct with the model unavailable | Old vector removed; indexed later |
| TS-021-4 | 4 | E | Save empty text | Unchanged, with the error at the field |
| TS-021-5 | 5 | E | Run the shared viewport check of [testing.md](../../testing.md#viewport-check) on Memories, with the correct dialog | No sideways scroll at 360, 576, 768, 992 and 1200 px; memory rows, paging, correct and delete are visible, unclipped and operable |

## L2-022: Delete memories

| Scenario | AC | Level | Arrange and act | Expected |
| --- | --- | --- | --- | --- |
| TS-022-1 | 1 | I | Delete a memory and search the database file and log for its text | Absent, and the next recall does not return it |
| TS-022-2 | 2 | I | Run extraction again and build a prompt; also delete while a comparison over the same source is running | The source messages are not used and the running job restores nothing |
| TS-022-3 | 3 | E | Open the delete dialog | It states that the chat message remains and that sent prompts stay in Tutti and with the provider |
| TS-022-4 | 4 | I | Restart and recall | Still absent |
| TS-022-5 | 5 | E | Run the shared viewport check of [testing.md](../../testing.md#viewport-check) on Memories, with the delete dialog | No sideways scroll at 360, 576, 768, 992 and 1200 px; the dialog text and buttons are visible, unclipped and operable |
