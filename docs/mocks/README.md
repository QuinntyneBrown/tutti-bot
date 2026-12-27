# Tutti Bot mocks

Static HTML mocks of every page, dialog and notification of Tutti Bot, one file per state. They are
built from the designs in [designs.md](../designs.md) on the tokens and component CSS of
[the design system](../design-system/README.md).

58 entries (20 pages, 22 dialogs, 16 notification sets), 359 state files, most drawn from the states of the
designs and the rest derived from them.

## Open them

Open [index.html](index.html) from disk; no server or network is needed.

- Each file has a bar with its sibling states, a note, a theme switch and a switch that hides the bar.
- Add `?theme=dark` or `?theme=light` to choose the theme, and `?chrome=0` to hide the bar.
- Buttons and links lead to the state they would produce. In a dialog, Tab stays inside, Escape
  leaves (not while busy), Enter presses the primary button and focus returns to what opened it.
- Toasts stay on screen: a static page does not dismiss them. The design system dismisses them
  after 5 seconds, except errors.

## Cast and catalog

All people, organisations, addresses, prices and numbers are invented. "Today" is 27 December 2026.

| Who or what | Role |
| --- | --- |
| Maya Okafor | The owner, the only user |
| Pippa | Default bot: family admin, school dates, renewals and birthdays |
| Scout | Bot that watches prices and news |
| Finch | Bot that tidies the photo inbox; paused |
| Theo and Ada Okafor, Nana Ifeoma | Contacts |
| Priya Raman | Theo's class teacher |
| Jordan Ellis | Contact read from a web page, unconfirmed |
| Harbour Brokers, Elm Park Primary | Entities |

## Where things are

| Path | What it holds |
| --- | --- |
| `manifest.json` | Every entry with its states, requirement IDs from [L2.md](../specs/L2.md), the design state each mock comes from, and a reason for each state that does not apply |
| `pages/`, `dialogs/`, `notifications/` | One HTML file per state |
| `assets/tokens.css` | An import of `../design-system/tokens/tokens.css`; component CSS is linked from the design system directly: Tutti's `components.css` and [`tutti-bot.css`](../design-system/assets/tutti-bot.css) for what Tutti lacks |
| `assets/fonts.css`, `assets/fonts/` | Inter and JetBrains Mono as the product ships them, with their licences |
| `assets/product.js` | Navigation and keyboard behaviour |
| `assets/mock.css`, `assets/mock.js` | The mock bar; not product UI |

## Screens every product has

Sign in (with used, expired, signed-out, refused and not-running states), settings, offline states,
a notification set and a page-not-found screen are included. There is no password reset, sign-up,
billing or "forbidden" screen: there are no accounts and there is one owner (L2-049). The designs
draw no permission, partial-data or very-long-list variants beyond those listed in the matrix.

## Derived states

The designs draw no page for these, so each is composed from a design state's own components:

- `pages/not-found`.
- The failed state of `end-meeting` and `cancel-job`.
- The busy and failed states of `retry-send`, `stop-watching` and `delete-record`.
- The invalid, busy and failed states of `containment-check`.
- The info, success, warning and danger states of `system-banner`.
- `goals/untrusted`, the `entity` drawer and the untrusted `life-event`, so that every record written from
  outside text can be confirmed (L2-009, L2-023).
- `delete-bot/default-bot`: the default bot is deleted only after another is chosen.

The `add-watch` dialog offers Hourly, Daily or Weekly and an optional target price, as the
[watchlist design](../detailed-designs/records/watchlists/README.md) holds them, where the design drew a number
of days. The containment check names the checked CLI.

## Differences from the designs

- On a phone, a list row's text keeps a readable width and its controls wrap below it. In the
  designs the text of rows on Settings, Memories, Policy and similar lists is squeezed to a few
  letters wide. The [Wrapping row](../design-system/components/wrapping-row.html) does this.
- Where the designs differ from Tutti's look without need, the mocks follow Tutti: empty states in
  a panel start at the left; the footer of an approval card sits 16 px under its content; sign in
  and page not found are Tutti's error page; the QR code tile has a line.
- Escape does not close a busy dialog, as the design system says. The designs close it.
- The WhatsApp and email mocks have a skip link.
- Fonts come from the packages the product ships, which set text about 1% differently from the
  Google Fonts copy the design preview loads.

## Open questions

- Containment check: the design records a pass with no box ticked. The mocks' invalid state ("Tick all four
  checks") is adopted by [ADR 0023](../adr/0023-choices-the-delivery-plan-makes.md).
- Should the Magic Patterns file take the phone row rule, the busy-dialog rule and the derived
  states, so that the designs and mocks agree again?

## Check and screenshot

```sh
python3 .claude/skills/writing-html-mocks/scripts/check_mocks.py docs/mocks --write
python3 .claude/skills/writing-html-mocks/scripts/screenshot_mocks.py docs/mocks
npm test
```

`check_mocks.py` rewrites `index.html` and the matrix below. `tests/mocks.spec.mjs` checks every
entry at 360 px and drives the keyboard, dialogs and toasts through page objects. Screenshots go to
`.cache/`, which is not committed.

## How they were checked

- Each of the 338 design states was compared by pixels with its mock in dark and light at 360, 768
  and 1280 px. All matched before the phone row rule; with it, only 360 px states with such rows differ, and since
  then the states listed under Differences above.
- axe (WCAG 2.2 AA) found nothing at 360 and 1280 px in both themes.
- All 354 mocks were looked at in both themes at all three widths.

The design system these mocks use is Tutti's, plus
[the components Tutti Bot adds](../design-system/SOURCE.md#additions). A component a later mock
needs is added to `docs/design-system/` first.

## Coverage

<!-- coverage:start -->

Legend: ✅ mock exists · ➖ not applicable (reason in manifest) · ❌ missing

### Pages

| Screen | default | loading | empty | error | offline | tutti-stopped | agent-signed-out | agent-limit | whatsapp-down | embedding-down | profile-missing | focus | not-found | invalid | saving | save-failed | paused | change-waiting | progress | untrusted | at-limit | no-times | research-off | no-folders | folder-invalid | sending | thinking | slow | how-is-it-going | progress-stopped | daily-limit | step-limit | too-long | invalid-answer | delivery-failed | live | bot-answering | skipped | processing | processing-failed | minutes | content-changed | approving | declining | approve-failed | expired | outcome-unclear | no-handler | research | photo | general-job | delete-record | unknown-send | list-unreadable | too-large | no-results | page-2 | indexing-later | extraction-failed | entities | life-events | pairing-loading | pairing | pairing-expired | pairing-failed | no-channel | approvals-paused | email-invalid | email-saving | email-failed | tls-error | override | override-run | token-rejected | containment-passed | keychain-unavailable | checking | agent-failing | catching-up | delay-slow | delay-unmeasured | token-missing | connecting | token-invalid | certificate | connected | profiles | profiles-checking | profiles-missing | data | data-invalid | first-bot | first-bot-invalid | finishing | finish-failed | done | link-used | link-expired | session-expired | Requirements |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| Bots (`bots`) | [✅](pages/bots/default.html) | [✅](pages/bots/loading.html) | [✅](pages/bots/empty.html) | [✅](pages/bots/error.html) | [✅](pages/bots/offline.html) | [✅](pages/bots/tutti-stopped.html) | [✅](pages/bots/agent-signed-out.html) | [✅](pages/bots/agent-limit.html) | [✅](pages/bots/whatsapp-down.html) | [✅](pages/bots/embedding-down.html) | [✅](pages/bots/profile-missing.html) | [✅](pages/bots/focus.html) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  | `L2-001`, `L2-019`, `L2-041`, `L2-051`, `L2-058`, `L2-059`, `L2-061`, `L2-063`, `L2-064`, `L2-065`, `L2-066`, `L2-075` |
| Bot profile (`bot-profile`) | [✅](pages/bot-profile/default.html) | [✅](pages/bot-profile/loading.html) | ➖ | [✅](pages/bot-profile/error.html) | [✅](pages/bot-profile/offline.html) |  |  |  |  |  |  | [✅](pages/bot-profile/focus.html) | [✅](pages/bot-profile/not-found.html) | [✅](pages/bot-profile/invalid.html) | [✅](pages/bot-profile/saving.html) | [✅](pages/bot-profile/save-failed.html) | [✅](pages/bot-profile/paused.html) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  | `L2-001`, `L2-002`, `L2-013`, `L2-020`, `L2-041`, `L2-065`, `L2-066`, `L2-067` |
| Goals (`goals`) | [✅](pages/goals/default.html) | [✅](pages/goals/loading.html) | [✅](pages/goals/empty.html) | [✅](pages/goals/error.html) | [✅](pages/goals/offline.html) |  |  |  |  |  |  | [✅](pages/goals/focus.html) |  |  |  |  |  | [✅](pages/goals/change-waiting.html) | [✅](pages/goals/progress.html) | [✅](pages/goals/untrusted.html) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  | `L2-003`, `L2-009`, `L2-034`, `L2-041`, `L2-052`, `L2-065`, `L2-066` |
| Schedule and limits (`limits`) | [✅](pages/limits/default.html) | [✅](pages/limits/loading.html) | ➖ | [✅](pages/limits/error.html) | [✅](pages/limits/offline.html) |  |  |  |  |  |  | [✅](pages/limits/focus.html) |  | [✅](pages/limits/invalid.html) | [✅](pages/limits/saving.html) | [✅](pages/limits/save-failed.html) |  |  |  |  | [✅](pages/limits/at-limit.html) | [✅](pages/limits/no-times.html) | [✅](pages/limits/research-off.html) | [✅](pages/limits/no-folders.html) | [✅](pages/limits/folder-invalid.html) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  | `L2-004`, `L2-005`, `L2-006`, `L2-008`, `L2-011`, `L2-012`, `L2-041`, `L2-051`, `L2-054`, `L2-065`, `L2-066`, `L2-067` |
| Chat (`chat`) | [✅](pages/chat/default.html) | [✅](pages/chat/loading.html) | [✅](pages/chat/empty.html) | [✅](pages/chat/error.html) | [✅](pages/chat/offline.html) | [✅](pages/chat/tutti-stopped.html) | [✅](pages/chat/agent-signed-out.html) | [✅](pages/chat/agent-limit.html) | [✅](pages/chat/whatsapp-down.html) | [✅](pages/chat/embedding-down.html) | [✅](pages/chat/profile-missing.html) | [✅](pages/chat/focus.html) |  |  |  |  | [✅](pages/chat/paused.html) |  |  |  |  |  |  |  |  | [✅](pages/chat/sending.html) | [✅](pages/chat/thinking.html) | [✅](pages/chat/slow.html) | [✅](pages/chat/how-is-it-going.html) | [✅](pages/chat/progress-stopped.html) | [✅](pages/chat/daily-limit.html) | [✅](pages/chat/step-limit.html) | [✅](pages/chat/too-long.html) | [✅](pages/chat/invalid-answer.html) | [✅](pages/chat/delivery-failed.html) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  | `L2-010`, `L2-011`, `L2-012`, `L2-013`, `L2-014`, `L2-015`, `L2-019`, `L2-041`, `L2-045`, `L2-051`, `L2-052`, `L2-058`, `L2-059`, `L2-060`, `L2-061`, `L2-063`, `L2-064`, `L2-065`, `L2-066`, `L2-067`, `L2-069`, `L2-070`, `L2-075` |
| Meetings (`meetings`) | [✅](pages/meetings/default.html) | [✅](pages/meetings/loading.html) | [✅](pages/meetings/empty.html) | [✅](pages/meetings/error.html) | [✅](pages/meetings/offline.html) | [✅](pages/meetings/tutti-stopped.html) |  | [✅](pages/meetings/agent-limit.html) |  |  |  | [✅](pages/meetings/focus.html) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  | [✅](pages/meetings/live.html) | [✅](pages/meetings/bot-answering.html) | [✅](pages/meetings/skipped.html) | [✅](pages/meetings/processing.html) | [✅](pages/meetings/processing-failed.html) | [✅](pages/meetings/minutes.html) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  | `L2-025`, `L2-041`, `L2-058`, `L2-059`, `L2-060`, `L2-061`, `L2-065`, `L2-066`, `L2-075` |
| Approvals (`approvals`) | [✅](pages/approvals/default.html) | [✅](pages/approvals/loading.html) | [✅](pages/approvals/empty.html) | [✅](pages/approvals/error.html) | [✅](pages/approvals/offline.html) | [✅](pages/approvals/tutti-stopped.html) |  |  |  |  |  | [✅](pages/approvals/focus.html) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  | [✅](pages/approvals/content-changed.html) | [✅](pages/approvals/approving.html) | [✅](pages/approvals/declining.html) | [✅](pages/approvals/approve-failed.html) | [✅](pages/approvals/expired.html) | [✅](pages/approvals/outcome-unclear.html) | [✅](pages/approvals/no-handler.html) | [✅](pages/approvals/research.html) | [✅](pages/approvals/photo.html) | [✅](pages/approvals/general-job.html) | [✅](pages/approvals/delete-record.html) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  | `L2-024`, `L2-034`, `L2-035`, `L2-036`, `L2-037`, `L2-038`, `L2-039`, `L2-041`, `L2-042`, `L2-052`, `L2-058`, `L2-061`, `L2-065`, `L2-066`, `L2-075` |
| Jobs (`jobs`) | [✅](pages/jobs/default.html) | [✅](pages/jobs/loading.html) | [✅](pages/jobs/empty.html) | [✅](pages/jobs/error.html) | [✅](pages/jobs/offline.html) | [✅](pages/jobs/tutti-stopped.html) | [✅](pages/jobs/agent-signed-out.html) | [✅](pages/jobs/agent-limit.html) |  |  | [✅](pages/jobs/profile-missing.html) | [✅](pages/jobs/focus.html) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  | [✅](pages/jobs/unknown-send.html) | [✅](pages/jobs/list-unreadable.html) | [✅](pages/jobs/too-large.html) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  | `L2-028`, `L2-029`, `L2-030`, `L2-041`, `L2-051`, `L2-058`, `L2-059`, `L2-061`, `L2-065`, `L2-066`, `L2-075` |
| Action log (`action-log`) | [✅](pages/action-log/default.html) | [✅](pages/action-log/loading.html) | [✅](pages/action-log/empty.html) | [✅](pages/action-log/error.html) | [✅](pages/action-log/offline.html) |  |  |  |  |  |  | [✅](pages/action-log/focus.html) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  | [✅](pages/action-log/no-results.html) | [✅](pages/action-log/page-2.html) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  | `L2-040`, `L2-041`, `L2-065`, `L2-066` |
| Memories (`memories`) | [✅](pages/memories/default.html) | [✅](pages/memories/loading.html) | [✅](pages/memories/empty.html) | [✅](pages/memories/error.html) | [✅](pages/memories/offline.html) |  |  |  |  | [✅](pages/memories/embedding-down.html) |  | [✅](pages/memories/focus.html) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  | [✅](pages/memories/indexing-later.html) | [✅](pages/memories/extraction-failed.html) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  | `L2-016`, `L2-019`, `L2-021`, `L2-041`, `L2-060`, `L2-064`, `L2-065`, `L2-066` |
| Watchlist (`watchlist`) | [✅](pages/watchlist/default.html) | [✅](pages/watchlist/loading.html) | [✅](pages/watchlist/empty.html) | [✅](pages/watchlist/error.html) | [✅](pages/watchlist/offline.html) |  |  |  |  |  |  | [✅](pages/watchlist/focus.html) |  |  |  |  |  |  |  |  |  |  | [✅](pages/watchlist/research-off.html) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  | `L2-026`, `L2-041`, `L2-051`, `L2-065`, `L2-066` |
| Shared records (`records`) | [✅](pages/records/default.html) | [✅](pages/records/loading.html) | [✅](pages/records/empty.html) | [✅](pages/records/error.html) | [✅](pages/records/offline.html) |  |  |  |  |  |  | [✅](pages/records/focus.html) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  | [✅](pages/records/entities.html) | [✅](pages/records/life-events.html) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  | `L2-023`, `L2-041`, `L2-065`, `L2-066` |
| Channels (`channels`) | [✅](pages/channels/default.html) | [✅](pages/channels/loading.html) | [✅](pages/channels/empty.html) | [✅](pages/channels/error.html) | [✅](pages/channels/offline.html) |  |  |  | [✅](pages/channels/whatsapp-down.html) |  |  | [✅](pages/channels/focus.html) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  | [✅](pages/channels/pairing-loading.html) | [✅](pages/channels/pairing.html) | [✅](pages/channels/pairing-expired.html) | [✅](pages/channels/pairing-failed.html) | [✅](pages/channels/no-channel.html) | [✅](pages/channels/approvals-paused.html) | [✅](pages/channels/email-invalid.html) | [✅](pages/channels/email-saving.html) | [✅](pages/channels/email-failed.html) | [✅](pages/channels/tls-error.html) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  | `L2-041`, `L2-045`, `L2-046`, `L2-047`, `L2-048`, `L2-050`, `L2-054`, `L2-063`, `L2-065`, `L2-066`, `L2-067` |
| Policy (`policy`) | [✅](pages/policy/default.html) | [✅](pages/policy/loading.html) | ➖ | [✅](pages/policy/error.html) | [✅](pages/policy/offline.html) |  |  |  |  |  |  | [✅](pages/policy/focus.html) |  | [✅](pages/policy/invalid.html) | [✅](pages/policy/saving.html) | [✅](pages/policy/save-failed.html) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  | [✅](pages/policy/override.html) | [✅](pages/policy/override-run.html) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  | `L2-034`, `L2-037`, `L2-041`, `L2-052`, `L2-065`, `L2-066`, `L2-067` |
| Settings (`settings`) | [✅](pages/settings/default.html) | [✅](pages/settings/loading.html) | ➖ | [✅](pages/settings/error.html) | [✅](pages/settings/offline.html) |  |  |  |  |  | [✅](pages/settings/profile-missing.html) | [✅](pages/settings/focus.html) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  | [✅](pages/settings/token-rejected.html) | [✅](pages/settings/containment-passed.html) | [✅](pages/settings/keychain-unavailable.html) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  | `L2-027`, `L2-041`, `L2-043`, `L2-050`, `L2-051`, `L2-053`, `L2-065`, `L2-066` |
| Health (`health`) | [✅](pages/health/default.html) | [✅](pages/health/loading.html) | ➖ | [✅](pages/health/error.html) | [✅](pages/health/offline.html) | [✅](pages/health/tutti-stopped.html) | [✅](pages/health/agent-signed-out.html) | [✅](pages/health/agent-limit.html) | [✅](pages/health/whatsapp-down.html) | [✅](pages/health/embedding-down.html) | [✅](pages/health/profile-missing.html) | [✅](pages/health/focus.html) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  | [✅](pages/health/checking.html) | [✅](pages/health/agent-failing.html) | [✅](pages/health/catching-up.html) | [✅](pages/health/delay-slow.html) | [✅](pages/health/delay-unmeasured.html) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  | `L2-018`, `L2-041`, `L2-051`, `L2-058`, `L2-059`, `L2-063`, `L2-064`, `L2-065`, `L2-070`, `L2-075` |
| Setup (`setup`) | [✅](pages/setup/default.html) | [✅](pages/setup/loading.html) | ➖ | [✅](pages/setup/error.html) |  | [✅](pages/setup/tutti-stopped.html) |  |  |  |  |  | [✅](pages/setup/focus.html) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  | [✅](pages/setup/token-missing.html) | [✅](pages/setup/connecting.html) | [✅](pages/setup/token-invalid.html) | [✅](pages/setup/certificate.html) | [✅](pages/setup/connected.html) | [✅](pages/setup/profiles.html) | [✅](pages/setup/profiles-checking.html) | [✅](pages/setup/profiles-missing.html) | [✅](pages/setup/data.html) | [✅](pages/setup/data-invalid.html) | [✅](pages/setup/first-bot.html) | [✅](pages/setup/first-bot-invalid.html) | [✅](pages/setup/finishing.html) | [✅](pages/setup/finish-failed.html) | [✅](pages/setup/done.html) |  |  |  | `L2-001`, `L2-027`, `L2-041`, `L2-046`, `L2-051`, `L2-053`, `L2-058`, `L2-065`, `L2-067` |
| Sign in (`sign-in`) | [✅](pages/sign-in/default.html) | [✅](pages/sign-in/loading.html) | ➖ | [✅](pages/sign-in/error.html) | [✅](pages/sign-in/offline.html) |  |  |  |  |  |  | [✅](pages/sign-in/focus.html) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  | [✅](pages/sign-in/link-used.html) | [✅](pages/sign-in/link-expired.html) | [✅](pages/sign-in/session-expired.html) | `L2-041`, `L2-049`, `L2-057`, `L2-065` |
| Toasts and banners (`notifications`) | [✅](pages/notifications/default.html) | ➖ | ➖ | ➖ |  |  |  |  |  |  |  | [✅](pages/notifications/focus.html) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  | `L2-045`, `L2-065`, `L2-067` |
| Page not found (`not-found`) | [✅](pages/not-found/default.html) | ➖ | ➖ | ➖ |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  | `L2-041` |

### Dialogs

| Screen | default | busy | invalid | failed | default-bot | edit | too-many | output | photo-done | photo-changed | schema-failed | rejected | redacted | untrusted | new-entity | new-event | certificate | rate-limited | Requirements |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| Navigation drawer (`navigation`) | [✅](dialogs/navigation/default.html) | ➖ | ➖ |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  | `L2-041`, `L2-044`, `L2-065` |
| New bot (`new-bot`) | [✅](dialogs/new-bot/default.html) | [✅](dialogs/new-bot/busy.html) | [✅](dialogs/new-bot/invalid.html) | [✅](dialogs/new-bot/failed.html) |  |  |  |  |  |  |  |  |  |  |  |  |  |  | `L2-001`, `L2-054`, `L2-067` |
| Delete bot (`delete-bot`) | [✅](dialogs/delete-bot/default.html) | [✅](dialogs/delete-bot/busy.html) | ➖ | [✅](dialogs/delete-bot/failed.html) | [✅](dialogs/delete-bot/default-bot.html) |  |  |  |  |  |  |  |  |  |  |  |  |  | `L2-001`, `L2-023`, `L2-040` |
| Add or edit a goal (`goal-editor`) | [✅](dialogs/goal-editor/default.html) | [✅](dialogs/goal-editor/busy.html) | [✅](dialogs/goal-editor/invalid.html) | [✅](dialogs/goal-editor/failed.html) |  | [✅](dialogs/goal-editor/edit.html) | [✅](dialogs/goal-editor/too-many.html) |  |  |  |  |  |  |  |  |  |  |  | `L2-003`, `L2-067` |
| Start a meeting (`start-meeting`) | [✅](dialogs/start-meeting/default.html) | [✅](dialogs/start-meeting/busy.html) | [✅](dialogs/start-meeting/invalid.html) | [✅](dialogs/start-meeting/failed.html) |  |  |  |  |  |  |  |  |  |  |  |  |  |  | `L2-025`, `L2-067` |
| End the meeting (`end-meeting`) | [✅](dialogs/end-meeting/default.html) | ➖ | ➖ | [✅](dialogs/end-meeting/failed.html) |  |  |  |  |  |  |  |  |  |  |  |  |  |  | `L2-025` |
| Try sending again (`retry-send`) | [✅](dialogs/retry-send/default.html) | [✅](dialogs/retry-send/busy.html) | ➖ | [✅](dialogs/retry-send/failed.html) |  |  |  |  |  |  |  |  |  |  |  |  |  |  | `L2-038` |
| Job details (`job-drawer`) | [✅](dialogs/job-drawer/default.html) | [✅](dialogs/job-drawer/busy.html) | ➖ |  |  |  |  | [✅](dialogs/job-drawer/output.html) | [✅](dialogs/job-drawer/photo-done.html) | [✅](dialogs/job-drawer/photo-changed.html) | [✅](dialogs/job-drawer/schema-failed.html) |  |  |  |  |  |  |  | `L2-010`, `L2-030`, `L2-039`, `L2-060` |
| Cancel a job (`cancel-job`) | [✅](dialogs/cancel-job/default.html) | ➖ | ➖ | [✅](dialogs/cancel-job/failed.html) |  |  |  |  |  |  |  |  |  |  |  |  |  |  | `L2-030` |
| Action log entry (`action-entry`) | [✅](dialogs/action-entry/default.html) | ➖ | ➖ |  |  |  |  |  |  |  |  | [✅](dialogs/action-entry/rejected.html) | [✅](dialogs/action-entry/redacted.html) |  |  |  |  |  | `L2-033`, `L2-040` |
| Correct a memory (`correct-memory`) | [✅](dialogs/correct-memory/default.html) | [✅](dialogs/correct-memory/busy.html) | [✅](dialogs/correct-memory/invalid.html) | [✅](dialogs/correct-memory/failed.html) |  |  |  |  |  |  |  |  |  |  |  |  |  |  | `L2-021`, `L2-067` |
| Delete a memory (`delete-memory`) | [✅](dialogs/delete-memory/default.html) | [✅](dialogs/delete-memory/busy.html) | ➖ | [✅](dialogs/delete-memory/failed.html) |  |  |  |  |  |  |  |  |  |  |  |  |  |  | `L2-022` |
| Watch something (`add-watch`) | [✅](dialogs/add-watch/default.html) | [✅](dialogs/add-watch/busy.html) | [✅](dialogs/add-watch/invalid.html) | [✅](dialogs/add-watch/failed.html) |  |  |  |  |  |  |  |  |  |  |  |  |  |  | `L2-026`, `L2-054`, `L2-067` |
| Watched item (`watch-item`) | [✅](dialogs/watch-item/default.html) | ➖ | ➖ |  |  |  |  |  |  |  |  |  |  | [✅](dialogs/watch-item/untrusted.html) |  |  |  |  | `L2-009`, `L2-026`, `L2-052` |
| Stop watching (`stop-watching`) | [✅](dialogs/stop-watching/default.html) | [✅](dialogs/stop-watching/busy.html) | ➖ | [✅](dialogs/stop-watching/failed.html) |  |  |  |  |  |  |  |  |  |  |  |  |  |  | `L2-026` |
| Contact (`contact`) | [✅](dialogs/contact/default.html) | ➖ | ➖ |  |  |  |  |  |  |  |  |  |  | [✅](dialogs/contact/untrusted.html) |  |  |  |  | `L2-023`, `L2-052` |
| Life event (`life-event`) | [✅](dialogs/life-event/default.html) | ➖ | ➖ |  |  |  |  |  |  |  |  |  |  | [✅](dialogs/life-event/untrusted.html) |  |  |  |  | `L2-023`, `L2-052` |
| Entity (`entity`) | [✅](dialogs/entity/default.html) | ➖ | ➖ |  |  |  |  |  |  |  |  |  |  | [✅](dialogs/entity/untrusted.html) |  |  |  |  | `L2-023`, `L2-052` |
| Add or edit a record (`record-editor`) | [✅](dialogs/record-editor/default.html) | [✅](dialogs/record-editor/busy.html) | [✅](dialogs/record-editor/invalid.html) | [✅](dialogs/record-editor/failed.html) |  | [✅](dialogs/record-editor/edit.html) |  |  |  |  |  |  |  |  | [✅](dialogs/record-editor/new-entity.html) | [✅](dialogs/record-editor/new-event.html) |  |  | `L2-023`, `L2-067` |
| Delete a record (`delete-record`) | [✅](dialogs/delete-record/default.html) | [✅](dialogs/delete-record/busy.html) | ➖ | [✅](dialogs/delete-record/failed.html) |  |  |  |  |  |  |  |  |  |  |  |  |  |  | `L2-023`, `L2-024` |
| Replace the Tutti token (`replace-token`) | [✅](dialogs/replace-token/default.html) | [✅](dialogs/replace-token/busy.html) | [✅](dialogs/replace-token/invalid.html) |  |  |  |  |  |  |  |  |  |  |  |  |  | [✅](dialogs/replace-token/certificate.html) | [✅](dialogs/replace-token/rate-limited.html) | `L2-027`, `L2-067` |
| Record the containment check (`containment-check`) | [✅](dialogs/containment-check/default.html) | [✅](dialogs/containment-check/busy.html) | [✅](dialogs/containment-check/invalid.html) | [✅](dialogs/containment-check/failed.html) |  |  |  |  |  |  |  |  |  |  |  |  |  |  | `L2-051` |

### Notifications

| Screen | info | success | warning | danger | approval | reply | limit | stacked | deleted | resumed | price-found | confirmed | reconnected | email-saved | connected | persistent | default | approved | declined | approval-long | code-wrong | code-expired | approvals-paused | progress | paused | too-long | notice-failure | notice-tutti-stopped | notice-signed-out | notice-limit | email-notice | email-fallback | email-approved | Requirements |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| Toast (`toast`) | [✅](notifications/toast/info.html) | [✅](notifications/toast/success.html) | [✅](notifications/toast/warning.html) | [✅](notifications/toast/danger.html) | [✅](notifications/toast/approval.html) | [✅](notifications/toast/reply.html) | [✅](notifications/toast/limit.html) | [✅](notifications/toast/stacked.html) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  | `L2-005`, `L2-012`, `L2-013`, `L2-038`, `L2-041`, `L2-045`, `L2-067` |
| Bot created or deleted (`bots-toast`) | ➖ | [✅](notifications/bots-toast/success.html) | ➖ | ➖ |  |  |  |  | [✅](notifications/bots-toast/deleted.html) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  | `L2-001` |
| Profile saved or bot resumed (`bot-profile-toast`) | ➖ | [✅](notifications/bot-profile-toast/success.html) | ➖ | ➖ |  |  |  |  |  | [✅](notifications/bot-profile-toast/resumed.html) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  | `L2-001`, `L2-002` |
| Goal saved (`goals-toast`) | ➖ | [✅](notifications/goals-toast/success.html) | ➖ | ➖ |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  | `L2-003` |
| Limits saved (`limits-toast`) | ➖ | [✅](notifications/limits-toast/success.html) | ➖ | ➖ |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  | `L2-011`, `L2-012` |
| Minutes ready (`meetings-toast`) | ➖ | [✅](notifications/meetings-toast/success.html) | ➖ | ➖ |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  | `L2-025` |
| Request approved or declined (`approvals-toast`) | [✅](notifications/approvals-toast/info.html) | [✅](notifications/approvals-toast/success.html) | ➖ | ➖ |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  | `L2-035`, `L2-042` |
| Job result or cancellation (`jobs-toast`) | [✅](notifications/jobs-toast/info.html) | [✅](notifications/jobs-toast/success.html) | ➖ | ➖ |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  | `L2-014`, `L2-030` |
| Memory corrected or deleted (`memories-toast`) | ➖ | [✅](notifications/memories-toast/success.html) | ➖ | ➖ |  |  |  |  | [✅](notifications/memories-toast/deleted.html) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  | `L2-021`, `L2-022` |
| Watchlist changes (`watchlist-toast`) | [✅](notifications/watchlist-toast/info.html) | [✅](notifications/watchlist-toast/success.html) | ➖ | ➖ |  |  |  |  |  |  | [✅](notifications/watchlist-toast/price-found.html) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  | `L2-005`, `L2-026` |
| Record changes (`records-toast`) | [✅](notifications/records-toast/info.html) | [✅](notifications/records-toast/success.html) | ➖ | ➖ |  |  |  |  |  |  |  | [✅](notifications/records-toast/confirmed.html) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  | `L2-023` |
| Channel changes (`channels-toast`) | ➖ | [✅](notifications/channels-toast/success.html) | ➖ | ➖ |  |  |  |  |  |  |  |  | [✅](notifications/channels-toast/reconnected.html) | [✅](notifications/channels-toast/email-saved.html) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  | `L2-046`, `L2-048`, `L2-050`, `L2-063` |
| Policy saved (`policy-toast`) | ➖ | [✅](notifications/policy-toast/success.html) | ➖ | ➖ |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  | `L2-034` |
| Settings saved or connected (`settings-toast`) | ➖ | [✅](notifications/settings-toast/success.html) | ➖ | ➖ |  |  |  |  |  |  |  |  |  |  | [✅](notifications/settings-toast/connected.html) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  | `L2-027`, `L2-043` |
| System banner (`system-banner`) | [✅](notifications/system-banner/info.html) | [✅](notifications/system-banner/success.html) | [✅](notifications/system-banner/warning.html) | [✅](notifications/system-banner/danger.html) |  |  |  |  |  |  |  |  |  |  |  | [✅](notifications/system-banner/persistent.html) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  | `L2-058`, `L2-059`, `L2-063`, `L2-064` |
| WhatsApp and email messages (`phone-message`) | ➖ | ➖ | ➖ | ➖ | [✅](notifications/phone-message/approval.html) |  |  |  |  |  |  |  |  |  |  |  | [✅](notifications/phone-message/default.html) | [✅](notifications/phone-message/approved.html) | [✅](notifications/phone-message/declined.html) | [✅](notifications/phone-message/approval-long.html) | [✅](notifications/phone-message/code-wrong.html) | [✅](notifications/phone-message/code-expired.html) | [✅](notifications/phone-message/approvals-paused.html) | [✅](notifications/phone-message/progress.html) | [✅](notifications/phone-message/paused.html) | [✅](notifications/phone-message/too-long.html) | [✅](notifications/phone-message/notice-failure.html) | [✅](notifications/phone-message/notice-tutti-stopped.html) | [✅](notifications/phone-message/notice-signed-out.html) | [✅](notifications/phone-message/notice-limit.html) | [✅](notifications/phone-message/email-notice.html) | [✅](notifications/phone-message/email-fallback.html) | [✅](notifications/phone-message/email-approved.html) | `L2-010`, `L2-012`, `L2-013`, `L2-014`, `L2-037`, `L2-039`, `L2-045`, `L2-047`, `L2-048`, `L2-058`, `L2-059`, `L2-063` |

<!-- coverage:end -->
