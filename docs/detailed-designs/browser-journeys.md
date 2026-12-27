# Browser journeys

These are the Playwright journeys across screens. Each runs in `tests/e2e` against `TuttiBot.TestHost`. Single
criteria are in each feature's `tests.md`; a journey checks that the screens work together and recover. The
screens and states are those of [designs.md](../designs.md).

## Harness

`tests/e2e/support/tutti-bot-fixture.ts` gives each test:

- a temporary data folder, the Tutti double, the fake sidecar and the fake mail server, each on a free port;
- `TuttiBot.TestHost`, and a `page` already signed in through a fresh sign-in link;
- `control`, which advances the clock, scripts the next model answer and injects faults;
- clean-up of every process and folder.

Selectors are roles and accessible names. Each screen has one page object in `tests/e2e/pages/`, one class in
each file.

| Page object | Route | Main members |
| --- | --- | --- |
| `SignInPage` | `/sign-in` | `open(link)`, `message` |
| `SetupPage` | `/setup` | `connect(address, token)`, `clientName`, `acknowledgeData()`, `createFirstBot()` |
| `ShellPage` | every route | `navigate(name)`, `banner(name)`, `toast`, `approvalCount`, `themeToggle` |
| `BotsPage` | `/bots` | `create(name, purpose)`, `row(name)`, `pause(name)`, `remove(name)` |
| `BotProfilePage` | `/bots/:botId/profile` | `agentsFile`, `purpose`, `save()` |
| `GoalsPage` | `/bots/:botId/goals` | `add(goal)`, `row(title)`, `notes(title)` |
| `LimitsPage` | `/bots/:botId/limits` | `steps`, `dailyCalls`, `addResearchTime(time)`, `addFolder(path)` |
| `ChatPage` | `/bots/:botId/chat` | `send(text)`, `message(text)`, `replyStatus`, `progressButton` |
| `MeetingsPage` | `/meetings` | `start(bots)`, `transcript`, `end()`, `minutes` |
| `ApprovalsPage` | `/approvals` | `open(kind)`, `content`, `approve()`, `decline()`, `status` |
| `JobsPage` | `/jobs` | `row(title)`, `cancel(title)`, `resolveUnknownSend()` |
| `ActionLogPage` | `/log` | `filter(bot, kind, outcome)`, `rows`, `nextPage()`, `open(row)` |
| `MemoriesPage` | `/bots/:botId/memories` | `row(text)`, `correct(text, next)`, `remove(text)` |
| `WatchlistPage` | `/bots/:botId/watchlist` | `add(item)`, `row(name)`, `history(name)` |
| `RecordsPage` | `/records/:kind` | `add(record)`, `open(name)`, `confirm()`, `remove()` |
| `ChannelsPage` | `/channels` | `pair()`, `pairingCode`, `saveEmail(settings)`, `state` |
| `PolicyPage` | `/policy` | `set(kind, value, bot?)`, `lifetimeHours` |
| `SettingsPage` | `/settings` | `replaceToken(token)`, `recordContainmentCheck(profile)` |
| `HealthPage` | `/health` | `dependency(name)`, `replyDelay` |

## Test data

`tests/e2e/data/` holds one builder in each file: `aBot` ("Scout", "Watch synthetic prices"), `aSecondBot`
("Ledger"), `aGoal`, `aMemory`, `aContact` ("Ana Example", `ana@example.com`), `aWatchItem` ("Test camera",
900.00 USD), `aResearchPage`, `aHostilePage`, `anEmailAnswer`, `aReplyAnswer` and `ownerNumber`.

## Journeys

| # | Journey | Steps | Visible outcomes | Recovery checked | Requirements |
| --- | --- | --- | --- | --- | --- |
| J1 | First run | Open the link; enter address and token; see profiles; acknowledge where data goes; create Scout | Client name; data statement; Scout listed; no job before the acknowledgement | Wrong token shows the `401` message and keeps the address; a used link shows "link used" and a new link works | `L2-027`, `L2-049`, `L2-051`, `L2-053` |
| J2 | Ask for work and check progress | Send "Find a synthetic price"; wait; select the progress button | Message marked sent; reply pending then shown; progress lists the job and its state | Stop the Tutti double: banner and unsent job; restart it: one job, banner gone | `L2-013`, `L2-014`, `L2-029`, `L2-058` |
| J3 | Approve exact content | Script an `email.send` answer; open Approvals; read recipient, subject, body; approve | Count badge 1 then 0; the fake server holds exactly that mail; log entry shows approval | Change the content before approval: "content changed", nothing sent, new request shown | `L2-036`, `L2-040`, `L2-042` |
| J4 | Decline and expire | Raise two requests; decline one; advance 24 h | Declined and Expired states; no mail | Approve an expired request through a stale tab: "expired", nothing runs | `L2-035`, `L2-037` |
| J5 | Manage memory | Chat; advance 10 min; open Memories; correct one; delete one | New memories with source and date; corrected mark; deleted text absent from the next prompt | Make the model unavailable while correcting: "indexed later"; restore it: indexed | `L2-016`, `L2-021`, `L2-022`, `L2-064` |
| J6 | Research with a hostile page | Record the containment check; add a research time; advance to it with `aHostilePage`; chat afterwards | Result shown with its web address; any proposed outside action asks | Remove the research profile: banner with instructions; no job runs unrestricted | `L2-008`, `L2-051`, `L2-052` |
| J7 | Meeting | Start with Scout and Ledger; send a message; end | Warning at start; answers one at a time; one minutes record; each bot has memories | Restart the host during processing: one minutes record, no doubled memories | `L2-025` |
| J8 | Shared records and watchlist | Add Ana with a follow-up; add the camera; advance | Ana visible to both bots; price with currency, source and time | A job fails twice on its schema: failure notice; item stays due once | `L2-023`, `L2-026`, `L2-060` |
| J9 | WhatsApp | Pair; send from the owner number; approve by code; disconnect | Pairing code then connected; message in chat; banner; notice sent by email without a code | Reconnect: banner clears; nothing sent twice | `L2-046`, `L2-047`, `L2-063` |
| J10 | Signed out and limits | Script `agent-signed-out`; then exhaust Scout's daily limit | Tutti's message unchanged; "held" reason in chat; one notice for the limit | Let a queued job start and pass midnight: held wake-ups handled once | `L2-012`, `L2-059` |
| J11 | Keyboard only | Repeat J3 and J5 with the keyboard | Visible focus everywhere; dialogs trap and return focus | Escape leaves each dialog with nothing changed | `L2-065`, `L2-067` |
| J12 | Host restart | Stop the host with a request waiting; start it | "Host not answering" within 10 s; the UI recovers by itself; request still waiting | The session survives the restart | `L2-041`, `L2-061` |

Every journey ends by running the automated accessibility check on each screen it visited, in both themes.
