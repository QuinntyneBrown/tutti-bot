# Tutti Bot issues

Tutti Bot tracks its epics and issues as numbered Markdown files in this folder,
not as GitHub Issues. The Issues Viewer in `tools/issues-viewer/` lists them,
shows their status and completion, and opens the documents they link to.

## Browse

From the repository root, with Node.js 22 or later:

```sh
npm run issues
```

Then open <http://127.0.0.1:4321>. The viewer needs no `npm ci`, listens only on
this computer and updates when a file changes. Set `PORT` to use another port,
for example when Tutti's own viewer already holds 4321:

```sh
PORT=4322 npm run issues
```

Without a server, open `tools/issues-viewer/index.html` from disk and choose the
repository folder.

## Index

The order and requirement coverage are in the [implementation plan](implementation-plan.md).

- [001 Ask a bot for work](001-ask-a-bot-for-work.md)
- [002 Approve an action](002-approve-an-action.md)
- [003 Check how work is going](003-check-how-work-is-going.md)
- [004 Get a job's result](004-get-a-jobs-result.md)
- [005 Install on macOS](005-install-on-macos.md)
- [006 Install on Windows](006-install-on-windows.md)
- [007 Sign in to Tutti Bot](007-sign-in-to-tutti-bot.md)
- [008 Connect to Tutti](008-connect-to-tutti.md)
- [009 Set up restricted agent profiles](009-set-up-restricted-agent-profiles.md)
- [010 Create or rename a bot](010-create-or-rename-a-bot.md)
- [011 Give a bot direction](011-give-a-bot-direction.md)
- [012 Get research at set times](012-get-research-at-set-times.md)
- [013 Be remembered by a bot](013-be-remembered-by-a-bot.md)
- [014 Withstand hostile content](014-withstand-hostile-content.md)
- [015 Decline an action](015-decline-an-action.md)
- [016 Approve changed content again](016-approve-changed-content-again.md)
- [017 Find a request expired](017-find-a-request-expired.md)
- [018 Send an email](018-send-an-email.md)
- [019 Resume after a restart](019-resume-after-a-restart.md)
- [020 Ride out a Tutti outage](020-ride-out-a-tutti-outage.md)
- [021 Restore a signed-out or limited agent](021-restore-a-signed-out-or-limited-agent.md)
- [022 Settle an unclear outcome](022-settle-an-unclear-outcome.md)
- [023 Watch a price or item](023-watch-a-price-or-item.md)
- [024 Be reminded of follow-ups](024-be-reminded-of-follow-ups.md)
- [025 Act on new files](025-act-on-new-files.md)
- [026 Set research times, folders and limits](026-set-research-times-folders-and-limits.md)
- [027 Follow and cancel jobs](027-follow-and-cancel-jobs.md)
- [028 Correct a memory](028-correct-a-memory.md)
- [029 Delete a memory](029-delete-a-memory.md)
- [030 Set what needs approval](030-set-what-needs-approval.md)
- [031 Review the action log](031-review-the-action-log.md)
- [032 Learn of an unusable model answer](032-learn-of-an-unusable-model-answer.md)
- [033 Reach a usage limit](033-reach-a-usage-limit.md)
- [034 Hear about a stalled job](034-hear-about-a-stalled-job.md)
- [035 Set up WhatsApp](035-set-up-whatsapp.md)
- [036 Chat on WhatsApp](036-chat-on-whatsapp.md)
- [037 Decide a request on WhatsApp](037-decide-a-request-on-whatsapp.md)
- [038 Set up email notices](038-set-up-email-notices.md)
- [039 Get notices when WhatsApp disconnects](039-get-notices-when-whatsapp-disconnects.md)
- [040 Keep shared records](040-keep-shared-records.md)
- [041 Confirm details from untrusted sources](041-confirm-details-from-untrusted-sources.md)
- [042 Hold a meeting with bots](042-hold-a-meeting-with-bots.md)
- [043 Pause and resume a bot](043-pause-and-resume-a-bot.md)
- [044 Check Tutti Bot's health](044-check-tutti-bots-health.md)
- [045 Have photos edited](045-have-photos-edited.md)
- [046 Approve a general job](046-approve-a-general-job.md)
- [047 Use by keyboard or screen reader](047-use-by-keyboard-or-screen-reader.md)
- [048 Use in a narrow or zoomed window](048-use-in-a-narrow-or-zoomed-window.md)
- [049 Recover an expired sign-in](049-recover-an-expired-sign-in.md)
- [050 Replace a rejected Tutti token](050-replace-a-rejected-tutti-token.md)
- [051 Catch up after memory indexing fails](051-catch-up-after-memory-indexing-fails.md)
- [052 Resolve an uncertain job send](052-resolve-an-uncertain-job-send.md)
- [053 Upgrade Tutti Bot](053-upgrade-tutti-bot.md)
- [054 Fix a failed start](054-fix-a-failed-start.md)
- [055 Delete a bot](055-delete-a-bot.md)
- [056 Handle an unavailable credential store](056-handle-an-unavailable-credential-store.md)
- [057 Choose a light or dark theme](057-choose-a-light-or-dark-theme.md)
- [058 Request spending or a sign-up](058-request-spending-or-a-sign-up.md)
- [059 Uninstall Tutti Bot](059-uninstall-tutti-bot.md)
- [060 Let Tutti hold schedules and workflows](060-let-tutti-hold-schedules-and-workflows.md)
- [061 Register action kinds and validate every proposal](061-register-action-kinds-and-validate-every-proposal.md)
- [062 Build the prompt from separate sections with a budget](062-build-the-prompt-from-separate-sections-with-a-budget.md)
- [063 Name the key tests and failure rows and keep doubles isolated](063-name-the-key-tests-and-failure-rows-and-keep-doubles-isolated.md)
- [064 Check the Tutti double against the client API](064-check-the-tutti-double-against-the-client-api.md)
- [065 Hand each ended job to a handler for its purpose](065-hand-each-ended-job-to-a-handler-for-its-purpose.md)
- [066 Draft any job from its purpose within Tutti's limits](066-draft-any-job-from-its-purpose-within-tuttis-limits.md)
- [067 Run research the bot proposes as a restricted Tutti job](067-run-research-the-bot-proposes-as-a-restricted-tutti-job.md)
- [068 Split the chat screen into transcript, composer and reply status](068-split-the-chat-screen-into-transcript-composer-and-reply-status.md)
- [069 Keep a long chat quick](069-keep-a-long-chat-quick.md)
- [070 Say why no reply will follow](070-say-why-no-reply-will-follow.md)
- [071 Record how long each chat reply takes](071-record-how-long-each-chat-reply-takes.md)
- [072 Keep secrets in the macOS Keychain](072-keep-secrets-in-the-macos-keychain.md)
- [073 Keep secrets in Windows Credential Manager](073-keep-secrets-in-windows-credential-manager.md)
- [074 Decide run or ask by policy and keep action states](074-decide-run-or-ask-by-policy-and-keep-action-states.md)
- [075 Bind each approval to the exact content](075-bind-each-approval-to-the-exact-content.md)
- [076 Show waiting requests with their whole content](076-show-waiting-requests-with-their-whole-content.md)
- [077 Approve a request on screen](077-approve-a-request-on-screen.md)
- [078 Show the number of waiting requests on every screen](078-show-the-number-of-waiting-requests-on-every-screen.md)
- [079 Answer "How's it going?" from saved state](079-answer-hows-it-going-from-saved-state.md)
- [080 Ask for progress with one button](080-ask-for-progress-with-one-button.md)
- [081 Run heartbeat checks, silent when nothing changed](081-run-heartbeat-checks-silent-when-nothing-changed.md)
- [082 Wake the bot when its job ends and post the result in the chat](082-wake-the-bot-when-its-job-ends-and-post-the-result-in-the-chat.md)
- [083 Accept Tutti's signed callbacks](083-accept-tuttis-signed-callbacks.md)
- [084 Follow job status live](084-follow-job-status-live.md)
- [085 Build a release package](085-build-a-release-package.md)
- [086 Install on macOS](086-install-on-macos.md)
- [087 Install on Windows](087-install-on-windows.md)
- [088 Show the design system patterns and keep every screen addressed](088-show-the-design-system-patterns-and-keep-every-screen-addressed.md)
- [089 Say within ten seconds that the host stopped](089-say-within-ten-seconds-that-the-host-stopped.md)
- [090 Check and keep the Tutti token](090-check-and-keep-the-tutti-token.md)
- [091 Connect to Tutti on the setup screen](091-connect-to-tutti-on-the-setup-screen.md)
- [092 Pause on a rejected token and honour Retry-After](092-pause-on-a-rejected-token-and-honour-retry-after.md)
- [093 State what leaves the computer before the first job](093-state-what-leaves-the-computer-before-the-first-job.md)
- [094 Keep jobs waiting for a missing profile and say how to add it](094-keep-jobs-waiting-for-a-missing-profile-and-say-how-to-add-it.md)
- [095 Show the connection and profiles on Settings](095-show-the-connection-and-profiles-on-settings.md)
- [096 Record the containment check before any research](096-record-the-containment-check-before-any-research.md)
- [097 Edit a bot's name, purpose and agents file](097-edit-a-bots-name-purpose-and-agents-file.md)
- [098 Add goals to a bot](098-add-goals-to-a-bot.md)
- [099 Edit, order and remove goals](099-edit-order-and-remove-goals.md)
- [100 Record goal progress from the bot](100-record-goal-progress-from-the-bot.md)
- [101 Ask before a bot changes a goal](101-ask-before-a-bot-changes-a-goal.md)
- [102 Research at set times](102-research-at-set-times.md)
- [103 Extract memories after a chat goes quiet](103-extract-memories-after-a-chat-goes-quiet.md)
- [104 Embed memories on this computer](104-embed-memories-on-this-computer.md)
- [105 Add, update or delete a memory against similar ones](105-add-update-or-delete-a-memory-against-similar-ones.md)
- [106 Recall only this bot's memories](106-recall-only-this-bots-memories.md)
- [107 Never recall a deleted memory](107-never-recall-a-deleted-memory.md)
- [108 Make tainted outside actions ask](108-make-tainted-outside-actions-ask.md)
- [109 Ask before research that follows outside text](109-ask-before-research-that-follows-outside-text.md)
- [110 Validate every boundary and hide internals in errors](110-validate-every-boundary-and-hide-internals-in-errors.md)
- [111 Start processes without a shell](111-start-processes-without-a-shell.md)
- [112 Keep data on this computer and load nothing from elsewhere](112-keep-data-on-this-computer-and-load-nothing-from-elsewhere.md)
- [113 Mark and confirm goals made from outside text](113-mark-and-confirm-goals-made-from-outside-text.md)
- [114 Decline a request](114-decline-a-request.md)
- [115 Ask again when the content changes](115-ask-again-when-the-content-changes.md)
- [116 Expire an unanswered request](116-expire-an-unanswered-request.md)
- [117 Show expired requests](117-show-expired-requests.md)
- [118 Store mail settings and send over TLS](118-store-mail-settings-and-send-over-tls.md)
- [119 Send an approved email](119-send-an-approved-email.md)
- [120 Keep wake-ups durable and ordered](120-keep-wake-ups-durable-and-ordered.md)
- [121 Reload unfinished work at start](121-reload-unfinished-work-at-start.md)
- [122 Mark a send with an unknown outcome and never repeat it](122-mark-a-send-with-an-unknown-outcome-and-never-repeat-it.md)
- [123 Lose and duplicate nothing at any crash point](123-lose-and-duplicate-nothing-at-any-crash-point.md)
- [124 Ride out a Tutti outage](124-ride-out-a-tutti-outage.md)
- [125 Pause proactive work when the agent is signed out or at its limit](125-pause-proactive-work-when-the-agent-is-signed-out-or-at-its-limit.md)
- [126 Try an unclear send again only with a new approval](126-try-an-unclear-send-again-only-with-a-new-approval.md)
- [127 Watch a price and record each reading](127-watch-a-price-and-record-each-reading.md)
- [128 See watched items and their prices](128-see-watched-items-and-their-prices.md)
- [129 Add and stop watched items](129-add-and-stop-watched-items.md)
- [130 Keep shared contacts that every bot can read](130-keep-shared-contacts-that-every-bot-can-read.md)
- [131 Keep entities and life events, and ask before deleting](131-keep-entities-and-life-events-and-ask-before-deleting.md)
- [132 Wake follow-up bots for birthdays and renewals](132-wake-follow-up-bots-for-birthdays-and-renewals.md)
- [133 Add contacts and due events to the prompt](133-add-contacts-and-due-events-to-the-prompt.md)
- [134 Choose watched folders](134-choose-watched-folders.md)
- [135 Wake a bot when a new file settles](135-wake-a-bot-when-a-new-file-settles.md)
- [136 Set steps, daily calls and approval lifetime for a bot](136-set-steps-daily-calls-and-approval-lifetime-for-a-bot.md)
- [137 List jobs with their state](137-list-jobs-with-their-state.md)
- [138 Open a job's detail](138-open-a-jobs-detail.md)
- [139 Cancel a job](139-cancel-a-job.md)
- [140 See what a bot remembers](140-see-what-a-bot-remembers.md)
- [141 Correct a memory](141-correct-a-memory.md)
- [142 Delete a memory from the screen](142-delete-a-memory-from-the-screen.md)
- [143 Set what needs approval](143-set-what-needs-approval.md)
- [144 Record every action for review](144-record-every-action-for-review.md)
- [145 Read and filter the action log](145-read-and-filter-the-action-log.md)
- [146 Open one action log entry](146-open-one-action-log-entry.md)
- [147 Retry once and tell the owner when an answer stays unusable](147-retry-once-and-tell-the-owner-when-an-answer-stays-unusable.md)
- [148 Keep step and daily limits across restarts](148-keep-step-and-daily-limits-across-restarts.md)
- [149 Report a stalled job once](149-report-a-stalled-job-once.md)
- [150 Keep the sidecar closed, plain and encrypted](150-keep-the-sidecar-closed-plain-and-encrypted.md)
- [151 Pair WhatsApp](151-pair-whatsapp.md)
- [152 Save each delivery and send it once](152-save-each-delivery-and-send-it-once.md)
- [153 Show what was not delivered](153-show-what-was-not-delivered.md)
- [154 Chat with bots on WhatsApp](154-chat-with-bots-on-whatsapp.md)
- [155 Decide a request on WhatsApp](155-decide-a-request-on-whatsapp.md)
- [156 Set up email notices on the Channels screen](156-set-up-email-notices-on-the-channels-screen.md)
- [157 Send notices by email while WhatsApp is disconnected](157-send-notices-by-email-while-whatsapp-is-disconnected.md)
- [158 Browse and search contacts](158-browse-and-search-contacts.md)
- [159 Add, edit and confirm contacts](159-add-edit-and-confirm-contacts.md)
- [160 Delete a shared record](160-delete-a-shared-record.md)
- [161 Browse, edit and confirm entities](161-browse-edit-and-confirm-entities.md)
- [162 Browse, edit and confirm life events](162-browse-edit-and-confirm-life-events.md)
- [163 Confirm details from untrusted sources before they are trusted](163-confirm-details-from-untrusted-sources-before-they-are-trusted.md)
- [164 Hold a meeting with two bots](164-hold-a-meeting-with-two-bots.md)
- [165 Write one minutes record when a meeting ends](165-write-one-minutes-record-when-a-meeting-ends.md)
- [166 Remember a meeting separately for each bot](166-remember-a-meeting-separately-for-each-bot.md)
- [167 Skip a bot that has reached its limit](167-skip-a-bot-that-has-reached-its-limit.md)
- [168 Start a meeting and follow its turns](168-start-a-meeting-and-follow-its-turns.md)
- [169 End a meeting and read its minutes](169-end-a-meeting-and-read-its-minutes.md)
- [170 Pause and resume a bot](170-pause-and-resume-a-bot.md)
- [171 Check Tutti Bot's health](171-check-tutti-bots-health.md)
- [172 Write safe diagnostic logs for 14 days](172-write-safe-diagnostic-logs-for-14-days.md)
- [173 Measure host performance](173-measure-host-performance.md)
- [174 Have photos edited from copies](174-have-photos-edited-from-copies.md)
- [175 Approve a general job before it runs](175-approve-a-general-job-before-it-runs.md)
- [176 Use every screen by keyboard and screen reader](176-use-every-screen-by-keyboard-and-screen-reader.md)
- [177 Use every screen in a narrow or zoomed window](177-use-every-screen-in-a-narrow-or-zoomed-window.md)
- [178 Recover an expired sign-in](178-recover-an-expired-sign-in.md)
- [179 Replace a rejected Tutti token](179-replace-a-rejected-tutti-token.md)
- [180 Catch up after memory indexing fails](180-catch-up-after-memory-indexing-fails.md)
- [181 Settle a job send whose outcome is unknown](181-settle-a-job-send-whose-outcome-is-unknown.md)
- [182 Upgrade keeping data](182-upgrade-keeping-data.md)
- [183 Explain a failed start](183-explain-a-failed-start.md)
- [184 Delete a bot](184-delete-a-bot.md)
- [185 Handle an unavailable credential store](185-handle-an-unavailable-credential-store.md)
- [186 Keep the design system intact](186-keep-the-design-system-intact.md)
- [187 Choose a light or dark theme](187-choose-a-light-or-dark-theme.md)
- [188 Ask for spending or a sign-up that nothing can carry out](188-ask-for-spending-or-a-sign-up-that-nothing-can-carry-out.md)
- [189 Uninstall Tutti Bot](189-uninstall-tutti-bot.md)
- [190 Let Tutti hold schedules and workflows when it can](190-let-tutti-hold-schedules-and-workflows-when-it-can.md)

## Write an issue

Copy [TEMPLATE.md](TEMPLATE.md) to `NNN-short-title.md`. Number from `001`
without gaps and never reuse a number.

| Line | Value |
| --- | --- |
| `# NNN Title` | The number and a short title |
| `**Status:**` | `Open` or `Completed` |
| `**Type:**` | `Slice`, `Epic`, `Bug` or `Operations` |
| `**Journey:**` | The exact journey name in `docs/journeys.md` |
| `**Effort:**` | A number of days |
| `- Parent epic …` | A link to the epic. Leave it out of an epic and of an issue with none. |
| `- Depends on …` | A link to each prerequisite. Leave it out when there is none. |

Each of these stays on a line of its own. Completion counts every issue except
epics. Checklist items (`- [ ]` and `- [x]`) are counted for each issue.

## Test the viewer

```sh
npm ci
npm test
```

The tests drive the viewer in Chromium over synthetic issues in temporary
folders, on free ports, and delete them afterwards. The first run downloads
Chromium.
