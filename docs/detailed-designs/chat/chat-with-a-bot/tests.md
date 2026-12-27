# Test scenarios: Chat with a bot and ask how work is going

Design: [README.md](README.md). Levels and shared fixtures are in [testing.md](../../testing.md).

## L2-013: Chats and messages

| Scenario | AC | Level | Arrange and act | Expected |
| --- | --- | --- | --- | --- |
| TS-013-1 | 1 | E | Send 1 character, then 4,000; time the display | Each is stored before the answer, shown within 1 s, and raises a wake-up |
| TS-013-2 | 2 | I | Send a message with no other change | The bot wakes |
| TS-013-3 | 3 | E | Script a reply | It appears without a reload |
| TS-013-4 | 4 | E | Send `<img src=x onerror=alert(1)>` and `<script>` | Shown as text; no dialog and no element is created |
| TS-013-5 | 5 | E | Send to a paused bot and to a bot at its limit | Each message is saved and the chat states why no reply follows |
| TS-013-6 | 6 | I | Send 4,001 characters from the UI and from WhatsApp | Saved, no job, and a reply asks for at most 4,000 |
| TS-013-7 | 7 | I | Reply from a wake-up that held untrusted text | The message carries the mark, also after records are confirmed |
| TS-013-8 | 8 | E | Run the shared viewport check of [testing.md](../../testing.md#viewport-check) on Chat | No sideways scroll at 360, 576, 768, 992 and 1200 px; the transcript, composer, send and progress buttons are visible, unclipped and operable |

## L2-014: Answer "How's it going?"

| Scenario | AC | Level | Arrange and act | Expected |
| --- | --- | --- | --- | --- |
| TS-014-1 | 1 | I | Seed queued with a waiting reason, running, waiting for approval, done and failed; ask | Each is listed with its state and the reason |
| TS-014-2 | 2 | I | Start a job from a chat and end it | The result is posted in that chat |
| TS-014-3 | 3 | I | Stop the double and ask | Last saved states with their read time |
| TS-014-4 | 4 | U | Ask "How's it going?", "hows it going", "HOW IS... how's it going!!" and the button | The first, second and button answer with no job; other sentences go to the model |
| TS-014-5 | 5 | E | Run the shared viewport check of [testing.md](../../testing.md#viewport-check) on Chat with a progress answer | No sideways scroll at 360, 576, 768, 992 and 1200 px; the answer lines and the progress button are visible, unclipped and operable |

## L2-070: Measure the chat reply delay

| Scenario | AC | Level | Arrange and act | Expected |
| --- | --- | --- | --- | --- |
| TS-070-1 | 1 | I | Deliver one reply with a double that delays queue and run | Queue, run, host and total times are recorded and consistent |
| TS-070-2 | 2 | I | Run 100 replies with no added delay | Host share at most 1 s at the 95th percentile |
| TS-070-3 | 3 | E | Open Health with recorded replies | Median and 95th percentile beside 20 s and 60 s |
| TS-070-4 | 4 | E | Open Health with no real measurement | The delay is stated as unmeasured |
| TS-070-5 | 5 | E | Run the shared viewport check of [testing.md](../../testing.md#viewport-check) on Health | No sideways scroll at 360, 576, 768, 992 and 1200 px; the delay figures and targets are visible, unclipped and operable |
