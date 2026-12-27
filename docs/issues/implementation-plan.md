# Implementation plan

Proposed by an agent. It orders the work that delivers every requirement in [L2](../specs/L2.md), journey by journey, highest value first.

- 60 epics (001–060), one for each row of [journeys](../journeys.md).
- 130 work items (061–190), 108.5 days in total.
- Already built and tested by the foundation: see [requirement coverage](#requirement-coverage).

## Rules for every item

- A change is a UTF-8 text patch of at most 24 KiB, tests included, without binaries, and leaves `npm test` green. An item that will not fit is split before it is sent.
- Items that edit the same files are chained by `Depends on`; all others may run in parallel. Each feature registers its services in a module class of its own, so shared module files stay out of the chains.
- An implementer changes only its own issue's `Status`. The merge updates `docs/journeys.md` and the epic's tick ([ADR 0023](../adr/0023-choices-the-delivery-plan-makes.md)).

## Order

Numbers are the value order: a prerequisite always has a lower number than the item that needs it. A wave holds items whose prerequisites are all in earlier waves.

| Issue | Title | Journey | Days | Wave | Depends on |
| --- | --- | --- | --- | --- | --- |
| [061](061-register-action-kinds-and-validate-every-proposal.md) | Register action kinds and validate every proposal | Ask a bot for work | 1 | 1 | — |
| [062](062-build-the-prompt-from-separate-sections-with-a-budget.md) | Build the prompt from separate sections with a budget | Ask a bot for work | 1 | 1 | — |
| [063](063-name-the-key-tests-and-failure-rows-and-keep-doubles-isolated.md) | Name the key tests and failure rows and keep doubles isolated | Ask a bot for work | 0.5 | 1 | — |
| [064](064-check-the-tutti-double-against-the-client-api.md) | Check the Tutti double against the client API | Ask a bot for work | 1 | 1 | — |
| [065](065-hand-each-ended-job-to-a-handler-for-its-purpose.md) | Hand each ended job to a handler for its purpose | Ask a bot for work | 1 | 2 | [061](061-register-action-kinds-and-validate-every-proposal.md) |
| [066](066-draft-any-job-from-its-purpose-within-tuttis-limits.md) | Draft any job from its purpose within Tutti's limits | Ask a bot for work | 1 | 3 | [062](062-build-the-prompt-from-separate-sections-with-a-budget.md), [065](065-hand-each-ended-job-to-a-handler-for-its-purpose.md) |
| [067](067-run-research-the-bot-proposes-as-a-restricted-tutti-job.md) | Run research the bot proposes as a restricted Tutti job | Ask a bot for work | 1 | 4 | [066](066-draft-any-job-from-its-purpose-within-tuttis-limits.md) |
| [068](068-split-the-chat-screen-into-transcript-composer-and-reply-status.md) | Split the chat screen into transcript, composer and reply status | Ask a bot for work | 0.5 | 1 | — |
| [069](069-keep-a-long-chat-quick.md) | Keep a long chat quick | Ask a bot for work | 0.5 | 2 | [068](068-split-the-chat-screen-into-transcript-composer-and-reply-status.md) |
| [070](070-say-why-no-reply-will-follow.md) | Say why no reply will follow | Ask a bot for work | 0.5 | 3 | [062](062-build-the-prompt-from-separate-sections-with-a-budget.md), [069](069-keep-a-long-chat-quick.md) |
| [071](071-record-how-long-each-chat-reply-takes.md) | Record how long each chat reply takes | Ask a bot for work | 0.5 | 4 | [070](070-say-why-no-reply-will-follow.md) |
| [072](072-keep-secrets-in-the-macos-keychain.md) | Keep secrets in the macOS Keychain | Ask a bot for work | 1 | 1 | — |
| [073](073-keep-secrets-in-windows-credential-manager.md) | Keep secrets in Windows Credential Manager | Ask a bot for work | 1 | 2 | [072](072-keep-secrets-in-the-macos-keychain.md) |
| [074](074-decide-run-or-ask-by-policy-and-keep-action-states.md) | Decide run or ask by policy and keep action states | Approve an action | 1 | 2 | [061](061-register-action-kinds-and-validate-every-proposal.md) |
| [075](075-bind-each-approval-to-the-exact-content.md) | Bind each approval to the exact content | Approve an action | 1 | 3 | [063](063-name-the-key-tests-and-failure-rows-and-keep-doubles-isolated.md), [074](074-decide-run-or-ask-by-policy-and-keep-action-states.md) |
| [076](076-show-waiting-requests-with-their-whole-content.md) | Show waiting requests with their whole content | Approve an action | 1 | 4 | [075](075-bind-each-approval-to-the-exact-content.md) |
| [077](077-approve-a-request-on-screen.md) | Approve a request on screen | Approve an action | 1 | 5 | [076](076-show-waiting-requests-with-their-whole-content.md) |
| [078](078-show-the-number-of-waiting-requests-on-every-screen.md) | Show the number of waiting requests on every screen | Approve an action | 0.5 | 6 | [077](077-approve-a-request-on-screen.md) |
| [079](079-answer-hows-it-going-from-saved-state.md) | Answer "How's it going?" from saved state | Check how work is going | 1 | 4 | [070](070-say-why-no-reply-will-follow.md), [074](074-decide-run-or-ask-by-policy-and-keep-action-states.md) |
| [080](080-ask-for-progress-with-one-button.md) | Ask for progress with one button | Check how work is going | 0.5 | 5 | [079](079-answer-hows-it-going-from-saved-state.md) |
| [081](081-run-heartbeat-checks-silent-when-nothing-changed.md) | Run heartbeat checks, silent when nothing changed | Get a job's result | 1 | 3 | [063](063-name-the-key-tests-and-failure-rows-and-keep-doubles-isolated.md), [065](065-hand-each-ended-job-to-a-handler-for-its-purpose.md) |
| [082](082-wake-the-bot-when-its-job-ends-and-post-the-result-in-the-chat.md) | Wake the bot when its job ends and post the result in the chat | Get a job's result | 1 | 6 | [067](067-run-research-the-bot-proposes-as-a-restricted-tutti-job.md), [080](080-ask-for-progress-with-one-button.md), [081](081-run-heartbeat-checks-silent-when-nothing-changed.md) |
| [083](083-accept-tuttis-signed-callbacks.md) | Accept Tutti's signed callbacks | Get a job's result | 1 | 7 | [082](082-wake-the-bot-when-its-job-ends-and-post-the-result-in-the-chat.md) |
| [084](084-follow-job-status-live.md) | Follow job status live | Get a job's result | 1 | 8 | [083](083-accept-tuttis-signed-callbacks.md) |
| [085](085-build-a-release-package.md) | Build a release package | Install on macOS | 1 | 2 | [072](072-keep-secrets-in-the-macos-keychain.md) |
| [086](086-install-on-macos.md) | Install on macOS | Install on macOS | 1 | 3 | [085](085-build-a-release-package.md) |
| [087](087-install-on-windows.md) | Install on Windows | Install on Windows | 1 | 3 | [073](073-keep-secrets-in-windows-credential-manager.md), [085](085-build-a-release-package.md) |
| [088](088-show-the-design-system-patterns-and-keep-every-screen-addressed.md) | Show the design system patterns and keep every screen addressed | Sign in to Tutti Bot | 0.5 | 7 | [078](078-show-the-number-of-waiting-requests-on-every-screen.md) |
| [089](089-say-within-ten-seconds-that-the-host-stopped.md) | Say within ten seconds that the host stopped | Sign in to Tutti Bot | 0.5 | 8 | [088](088-show-the-design-system-patterns-and-keep-every-screen-addressed.md) |
| [090](090-check-and-keep-the-tutti-token.md) | Check and keep the Tutti token | Connect to Tutti | 1 | 9 | [072](072-keep-secrets-in-the-macos-keychain.md), [084](084-follow-job-status-live.md) |
| [091](091-connect-to-tutti-on-the-setup-screen.md) | Connect to Tutti on the setup screen | Connect to Tutti | 1 | 10 | [090](090-check-and-keep-the-tutti-token.md) |
| [092](092-pause-on-a-rejected-token-and-honour-retry-after.md) | Pause on a rejected token and honour Retry-After | Connect to Tutti | 0.5 | 10 | [090](090-check-and-keep-the-tutti-token.md) |
| [093](093-state-what-leaves-the-computer-before-the-first-job.md) | State what leaves the computer before the first job | Connect to Tutti | 0.5 | 11 | [091](091-connect-to-tutti-on-the-setup-screen.md), [092](092-pause-on-a-rejected-token-and-honour-retry-after.md) |
| [094](094-keep-jobs-waiting-for-a-missing-profile-and-say-how-to-add-it.md) | Keep jobs waiting for a missing profile and say how to add it | Set up restricted agent profiles | 0.5 | 9 | [089](089-say-within-ten-seconds-that-the-host-stopped.md) |
| [095](095-show-the-connection-and-profiles-on-settings.md) | Show the connection and profiles on Settings | Set up restricted agent profiles | 0.5 | 10 | [094](094-keep-jobs-waiting-for-a-missing-profile-and-say-how-to-add-it.md) |
| [096](096-record-the-containment-check-before-any-research.md) | Record the containment check before any research | Set up restricted agent profiles | 0.5 | 11 | [067](067-run-research-the-bot-proposes-as-a-restricted-tutti-job.md), [095](095-show-the-connection-and-profiles-on-settings.md) |
| [097](097-edit-a-bots-name-purpose-and-agents-file.md) | Edit a bot's name, purpose and agents file | Create or rename a bot | 1 | 2 | [062](062-build-the-prompt-from-separate-sections-with-a-budget.md) |
| [098](098-add-goals-to-a-bot.md) | Add goals to a bot | Give a bot direction | 1 | 2 | [062](062-build-the-prompt-from-separate-sections-with-a-budget.md) |
| [099](099-edit-order-and-remove-goals.md) | Edit, order and remove goals | Give a bot direction | 1 | 3 | [098](098-add-goals-to-a-bot.md) |
| [100](100-record-goal-progress-from-the-bot.md) | Record goal progress from the bot | Give a bot direction | 0.5 | 4 | [074](074-decide-run-or-ask-by-policy-and-keep-action-states.md), [099](099-edit-order-and-remove-goals.md) |
| [101](101-ask-before-a-bot-changes-a-goal.md) | Ask before a bot changes a goal | Give a bot direction | 1 | 6 | [077](077-approve-a-request-on-screen.md), [100](100-record-goal-progress-from-the-bot.md) |
| [102](102-research-at-set-times.md) | Research at set times | Get research at set times | 1 | 5 | [067](067-run-research-the-bot-proposes-as-a-restricted-tutti-job.md), [081](081-run-heartbeat-checks-silent-when-nothing-changed.md) |
| [103](103-extract-memories-after-a-chat-goes-quiet.md) | Extract memories after a chat goes quiet | Be remembered by a bot | 1 | 7 | [082](082-wake-the-bot-when-its-job-ends-and-post-the-result-in-the-chat.md) |
| [104](104-embed-memories-on-this-computer.md) | Embed memories on this computer | Be remembered by a bot | 1 | 8 | [103](103-extract-memories-after-a-chat-goes-quiet.md) |
| [105](105-add-update-or-delete-a-memory-against-similar-ones.md) | Add, update or delete a memory against similar ones | Be remembered by a bot | 1 | 9 | [104](104-embed-memories-on-this-computer.md) |
| [106](106-recall-only-this-bots-memories.md) | Recall only this bot's memories | Be remembered by a bot | 1 | 10 | [105](105-add-update-or-delete-a-memory-against-similar-ones.md) |
| [107](107-never-recall-a-deleted-memory.md) | Never recall a deleted memory | Be remembered by a bot | 1 | 11 | [106](106-recall-only-this-bots-memories.md) |
| [108](108-make-tainted-outside-actions-ask.md) | Make tainted outside actions ask | Withstand hostile content | 1 | 7 | [075](075-bind-each-approval-to-the-exact-content.md), [082](082-wake-the-bot-when-its-job-ends-and-post-the-result-in-the-chat.md) |
| [109](109-ask-before-research-that-follows-outside-text.md) | Ask before research that follows outside text | Withstand hostile content | 0.5 | 8 | [101](101-ask-before-a-bot-changes-a-goal.md), [108](108-make-tainted-outside-actions-ask.md) |
| [110](110-validate-every-boundary-and-hide-internals-in-errors.md) | Validate every boundary and hide internals in errors | Withstand hostile content | 1 | 9 | [109](109-ask-before-research-that-follows-outside-text.md) |
| [111](111-start-processes-without-a-shell.md) | Start processes without a shell | Withstand hostile content | 0.5 | 10 | [110](110-validate-every-boundary-and-hide-internals-in-errors.md) |
| [112](112-keep-data-on-this-computer-and-load-nothing-from-elsewhere.md) | Keep data on this computer and load nothing from elsewhere | Withstand hostile content | 0.5 | 11 | [083](083-accept-tuttis-signed-callbacks.md), [111](111-start-processes-without-a-shell.md) |
| [113](113-mark-and-confirm-goals-made-from-outside-text.md) | Mark and confirm goals made from outside text | Withstand hostile content | 0.5 | 8 | [101](101-ask-before-a-bot-changes-a-goal.md), [108](108-make-tainted-outside-actions-ask.md) |
| [114](114-decline-a-request.md) | Decline a request | Decline an action | 0.5 | 9 | [109](109-ask-before-research-that-follows-outside-text.md) |
| [115](115-ask-again-when-the-content-changes.md) | Ask again when the content changes | Approve changed content again | 1 | 10 | [114](114-decline-a-request.md) |
| [116](116-expire-an-unanswered-request.md) | Expire an unanswered request | Find a request expired | 0.5 | 11 | [115](115-ask-again-when-the-content-changes.md) |
| [117](117-show-expired-requests.md) | Show expired requests | Find a request expired | 0.5 | 12 | [116](116-expire-an-unanswered-request.md) |
| [118](118-store-mail-settings-and-send-over-tls.md) | Store mail settings and send over TLS | Send an email | 1 | 10 | [090](090-check-and-keep-the-tutti-token.md), [104](104-embed-memories-on-this-computer.md) |
| [119](119-send-an-approved-email.md) | Send an approved email | Send an email | 1 | 11 | [115](115-ask-again-when-the-content-changes.md), [118](118-store-mail-settings-and-send-over-tls.md) |
| [120](120-keep-wake-ups-durable-and-ordered.md) | Keep wake-ups durable and ordered | Resume after a restart | 1 | 2 | [062](062-build-the-prompt-from-separate-sections-with-a-budget.md) |
| [121](121-reload-unfinished-work-at-start.md) | Reload unfinished work at start | Resume after a restart | 1 | 12 | [084](084-follow-job-status-live.md), [102](102-research-at-set-times.md), [116](116-expire-an-unanswered-request.md), [120](120-keep-wake-ups-durable-and-ordered.md) |
| [122](122-mark-a-send-with-an-unknown-outcome-and-never-repeat-it.md) | Mark a send with an unknown outcome and never repeat it | Resume after a restart | 1 | 13 | [119](119-send-an-approved-email.md), [121](121-reload-unfinished-work-at-start.md) |
| [123](123-lose-and-duplicate-nothing-at-any-crash-point.md) | Lose and duplicate nothing at any crash point | Resume after a restart | 1 | 14 | [122](122-mark-a-send-with-an-unknown-outcome-and-never-repeat-it.md) |
| [124](124-ride-out-a-tutti-outage.md) | Ride out a Tutti outage | Ride out a Tutti outage | 1 | 12 | [093](093-state-what-leaves-the-computer-before-the-first-job.md), [094](094-keep-jobs-waiting-for-a-missing-profile-and-say-how-to-add-it.md) |
| [125](125-pause-proactive-work-when-the-agent-is-signed-out-or-at-its-limit.md) | Pause proactive work when the agent is signed out or at its limit | Restore a signed-out or limited agent | 1 | 13 | [124](124-ride-out-a-tutti-outage.md) |
| [126](126-try-an-unclear-send-again-only-with-a-new-approval.md) | Try an unclear send again only with a new approval | Settle an unclear outcome | 1 | 14 | [117](117-show-expired-requests.md), [122](122-mark-a-send-with-an-unknown-outcome-and-never-repeat-it.md) |
| [127](127-watch-a-price-and-record-each-reading.md) | Watch a price and record each reading | Watch a price or item | 1 | 7 | [082](082-wake-the-bot-when-its-job-ends-and-post-the-result-in-the-chat.md) |
| [128](128-see-watched-items-and-their-prices.md) | See watched items and their prices | Watch a price or item | 1 | 8 | [127](127-watch-a-price-and-record-each-reading.md) |
| [129](129-add-and-stop-watched-items.md) | Add and stop watched items | Watch a price or item | 1 | 9 | [128](128-see-watched-items-and-their-prices.md) |
| [130](130-keep-shared-contacts-that-every-bot-can-read.md) | Keep shared contacts that every bot can read | Be reminded of follow-ups | 1 | 3 | [062](062-build-the-prompt-from-separate-sections-with-a-budget.md), [074](074-decide-run-or-ask-by-policy-and-keep-action-states.md) |
| [131](131-keep-entities-and-life-events-and-ask-before-deleting.md) | Keep entities and life events, and ask before deleting | Be reminded of follow-ups | 1 | 15 | [126](126-try-an-unclear-send-again-only-with-a-new-approval.md), [130](130-keep-shared-contacts-that-every-bot-can-read.md) |
| [132](132-wake-follow-up-bots-for-birthdays-and-renewals.md) | Wake follow-up bots for birthdays and renewals | Be reminded of follow-ups | 0.5 | 16 | [131](131-keep-entities-and-life-events-and-ask-before-deleting.md) |
| [133](133-add-contacts-and-due-events-to-the-prompt.md) | Add contacts and due events to the prompt | Be reminded of follow-ups | 0.5 | 17 | [132](132-wake-follow-up-bots-for-birthdays-and-renewals.md) |
| [134](134-choose-watched-folders.md) | Choose watched folders | Act on new files | 1 | 12 | [102](102-research-at-set-times.md), [112](112-keep-data-on-this-computer-and-load-nothing-from-elsewhere.md) |
| [135](135-wake-a-bot-when-a-new-file-settles.md) | Wake a bot when a new file settles | Act on new files | 1 | 13 | [134](134-choose-watched-folders.md) |
| [136](136-set-steps-daily-calls-and-approval-lifetime-for-a-bot.md) | Set steps, daily calls and approval lifetime for a bot | Set research times, folders and limits | 1 | 13 | [097](097-edit-a-bots-name-purpose-and-agents-file.md), [134](134-choose-watched-folders.md) |
| [137](137-list-jobs-with-their-state.md) | List jobs with their state | Follow and cancel jobs | 1 | 9 | [084](084-follow-job-status-live.md) |
| [138](138-open-a-jobs-detail.md) | Open a job's detail | Follow and cancel jobs | 0.5 | 10 | [137](137-list-jobs-with-their-state.md) |
| [139](139-cancel-a-job.md) | Cancel a job | Follow and cancel jobs | 0.5 | 11 | [138](138-open-a-jobs-detail.md) |
| [140](140-see-what-a-bot-remembers.md) | See what a bot remembers | Correct a memory | 1 | 12 | [107](107-never-recall-a-deleted-memory.md) |
| [141](141-correct-a-memory.md) | Correct a memory | Correct a memory | 1 | 13 | [140](140-see-what-a-bot-remembers.md) |
| [142](142-delete-a-memory-from-the-screen.md) | Delete a memory from the screen | Delete a memory | 0.5 | 14 | [141](141-correct-a-memory.md) |
| [143](143-set-what-needs-approval.md) | Set what needs approval | Set what needs approval | 1 | 3 | [074](074-decide-run-or-ask-by-policy-and-keep-action-states.md) |
| [144](144-record-every-action-for-review.md) | Record every action for review | Review the action log | 1 | 12 | [116](116-expire-an-unanswered-request.md) |
| [145](145-read-and-filter-the-action-log.md) | Read and filter the action log | Review the action log | 1 | 13 | [144](144-record-every-action-for-review.md) |
| [146](146-open-one-action-log-entry.md) | Open one action log entry | Review the action log | 0.5 | 14 | [145](145-read-and-filter-the-action-log.md) |
| [147](147-retry-once-and-tell-the-owner-when-an-answer-stays-unusable.md) | Retry once and tell the owner when an answer stays unusable | Learn of an unusable model answer | 1 | 10 | [105](105-add-update-or-delete-a-memory-against-similar-ones.md), [120](120-keep-wake-ups-durable-and-ordered.md) |
| [148](148-keep-step-and-daily-limits-across-restarts.md) | Keep step and daily limits across restarts | Reach a usage limit | 1 | 11 | [147](147-retry-once-and-tell-the-owner-when-an-answer-stays-unusable.md) |
| [149](149-report-a-stalled-job-once.md) | Report a stalled job once | Hear about a stalled job | 1 | 14 | [084](084-follow-job-status-live.md), [135](135-wake-a-bot-when-a-new-file-settles.md) |
| [150](150-keep-the-sidecar-closed-plain-and-encrypted.md) | Keep the sidecar closed, plain and encrypted | Set up WhatsApp | 0.5 | 1 | — |
| [151](151-pair-whatsapp.md) | Pair WhatsApp | Set up WhatsApp | 1 | 10 | [090](090-check-and-keep-the-tutti-token.md), [150](150-keep-the-sidecar-closed-plain-and-encrypted.md) |
| [152](152-save-each-delivery-and-send-it-once.md) | Save each delivery and send it once | Chat on WhatsApp | 1 | 11 | [075](075-bind-each-approval-to-the-exact-content.md), [118](118-store-mail-settings-and-send-over-tls.md) |
| [153](153-show-what-was-not-delivered.md) | Show what was not delivered | Chat on WhatsApp | 1 | 12 | [152](152-save-each-delivery-and-send-it-once.md) |
| [154](154-chat-with-bots-on-whatsapp.md) | Chat with bots on WhatsApp | Chat on WhatsApp | 1 | 12 | [095](095-show-the-connection-and-profiles-on-settings.md), [151](151-pair-whatsapp.md), [152](152-save-each-delivery-and-send-it-once.md) |
| [155](155-decide-a-request-on-whatsapp.md) | Decide a request on WhatsApp | Decide a request on WhatsApp | 1 | 15 | [126](126-try-an-unclear-send-again-only-with-a-new-approval.md), [154](154-chat-with-bots-on-whatsapp.md) |
| [156](156-set-up-email-notices-on-the-channels-screen.md) | Set up email notices on the Channels screen | Set up email notices | 1 | 12 | [151](151-pair-whatsapp.md), [152](152-save-each-delivery-and-send-it-once.md) |
| [157](157-send-notices-by-email-while-whatsapp-is-disconnected.md) | Send notices by email while WhatsApp is disconnected | Get notices when WhatsApp disconnects | 1 | 14 | [125](125-pause-proactive-work-when-the-agent-is-signed-out-or-at-its-limit.md), [154](154-chat-with-bots-on-whatsapp.md), [156](156-set-up-email-notices-on-the-channels-screen.md) |
| [158](158-browse-and-search-contacts.md) | Browse and search contacts | Keep shared records | 1 | 17 | [132](132-wake-follow-up-bots-for-birthdays-and-renewals.md) |
| [159](159-add-edit-and-confirm-contacts.md) | Add, edit and confirm contacts | Keep shared records | 1 | 18 | [158](158-browse-and-search-contacts.md) |
| [160](160-delete-a-shared-record.md) | Delete a shared record | Keep shared records | 0.5 | 19 | [159](159-add-edit-and-confirm-contacts.md) |
| [161](161-browse-edit-and-confirm-entities.md) | Browse, edit and confirm entities | Keep shared records | 1 | 20 | [160](160-delete-a-shared-record.md) |
| [162](162-browse-edit-and-confirm-life-events.md) | Browse, edit and confirm life events | Keep shared records | 1 | 21 | [161](161-browse-edit-and-confirm-entities.md) |
| [163](163-confirm-details-from-untrusted-sources-before-they-are-trusted.md) | Confirm details from untrusted sources before they are trusted | Confirm details from untrusted sources | 0.5 | 22 | [133](133-add-contacts-and-due-events-to-the-prompt.md), [162](162-browse-edit-and-confirm-life-events.md) |
| [164](164-hold-a-meeting-with-two-bots.md) | Hold a meeting with two bots | Hold a meeting with bots | 1 | 14 | [106](106-recall-only-this-bots-memories.md), [130](130-keep-shared-contacts-that-every-bot-can-read.md), [136](136-set-steps-daily-calls-and-approval-lifetime-for-a-bot.md) |
| [165](165-write-one-minutes-record-when-a-meeting-ends.md) | Write one minutes record when a meeting ends | Hold a meeting with bots | 1 | 23 | [147](147-retry-once-and-tell-the-owner-when-an-answer-stays-unusable.md), [163](163-confirm-details-from-untrusted-sources-before-they-are-trusted.md), [164](164-hold-a-meeting-with-two-bots.md) |
| [166](166-remember-a-meeting-separately-for-each-bot.md) | Remember a meeting separately for each bot | Hold a meeting with bots | 0.5 | 24 | [107](107-never-recall-a-deleted-memory.md), [165](165-write-one-minutes-record-when-a-meeting-ends.md) |
| [167](167-skip-a-bot-that-has-reached-its-limit.md) | Skip a bot that has reached its limit | Hold a meeting with bots | 0.5 | 25 | [166](166-remember-a-meeting-separately-for-each-bot.md) |
| [168](168-start-a-meeting-and-follow-its-turns.md) | Start a meeting and follow its turns | Hold a meeting with bots | 1 | 26 | [167](167-skip-a-bot-that-has-reached-its-limit.md) |
| [169](169-end-a-meeting-and-read-its-minutes.md) | End a meeting and read its minutes | Hold a meeting with bots | 1 | 27 | [168](168-start-a-meeting-and-follow-its-turns.md) |
| [170](170-pause-and-resume-a-bot.md) | Pause and resume a bot | Pause and resume a bot | 1 | 14 | [136](136-set-steps-daily-calls-and-approval-lifetime-for-a-bot.md), [148](148-keep-step-and-daily-limits-across-restarts.md) |
| [171](171-check-tutti-bots-health.md) | Check Tutti Bot's health | Check Tutti Bot's health | 1 | 5 | [071](071-record-how-long-each-chat-reply-takes.md) |
| [172](172-write-safe-diagnostic-logs-for-14-days.md) | Write safe diagnostic logs for 14 days | Check Tutti Bot's health | 0.5 | 10 | [110](110-validate-every-boundary-and-hide-internals-in-errors.md) |
| [173](173-measure-host-performance.md) | Measure host performance | Check Tutti Bot's health | 1 | 13 | [106](106-recall-only-this-bots-memories.md), [121](121-reload-unfinished-work-at-start.md) |
| [174](174-have-photos-edited-from-copies.md) | Have photos edited from copies | Have photos edited | 1 | 13 | [134](134-choose-watched-folders.md) |
| [175](175-approve-a-general-job-before-it-runs.md) | Approve a general job before it runs | Approve a general job | 1 | 16 | [131](131-keep-entities-and-life-events-and-ask-before-deleting.md) |
| [176](176-use-every-screen-by-keyboard-and-screen-reader.md) | Use every screen by keyboard and screen reader | Use by keyboard or screen reader | 1 | 20 | [129](129-add-and-stop-watched-items.md), [142](142-delete-a-memory-from-the-screen.md), [143](143-set-what-needs-approval.md), [145](145-read-and-filter-the-action-log.md), [157](157-send-notices-by-email-while-whatsapp-is-disconnected.md), [160](160-delete-a-shared-record.md) |
| [177](177-use-every-screen-in-a-narrow-or-zoomed-window.md) | Use every screen in a narrow or zoomed window | Use in a narrow or zoomed window | 1 | 28 | [138](138-open-a-jobs-detail.md), [146](146-open-one-action-log-entry.md), [169](169-end-a-meeting-and-read-its-minutes.md), [171](171-check-tutti-bots-health.md), [176](176-use-every-screen-by-keyboard-and-screen-reader.md) |
| [178](178-recover-an-expired-sign-in.md) | Recover an expired sign-in | Recover an expired sign-in | 0.5 | 9 | [089](089-say-within-ten-seconds-that-the-host-stopped.md) |
| [179](179-replace-a-rejected-tutti-token.md) | Replace a rejected Tutti token | Replace a rejected Tutti token | 0.5 | 13 | [092](092-pause-on-a-rejected-token-and-honour-retry-after.md), [096](096-record-the-containment-check-before-any-research.md), [154](154-chat-with-bots-on-whatsapp.md) |
| [180](180-catch-up-after-memory-indexing-fails.md) | Catch up after memory indexing fails | Catch up after memory indexing fails | 0.5 | 11 | [106](106-recall-only-this-bots-memories.md) |
| [181](181-settle-a-job-send-whose-outcome-is-unknown.md) | Settle a job send whose outcome is unknown | Resolve an uncertain job send | 1 | 13 | [124](124-ride-out-a-tutti-outage.md), [139](139-cancel-a-job.md) |
| [182](182-upgrade-keeping-data.md) | Upgrade keeping data | Upgrade Tutti Bot | 1 | 4 | [086](086-install-on-macos.md), [087](087-install-on-windows.md) |
| [183](183-explain-a-failed-start.md) | Explain a failed start | Fix a failed start | 0.5 | 1 | — |
| [184](184-delete-a-bot.md) | Delete a bot | Delete a bot | 1 | 22 | [146](146-open-one-action-log-entry.md), [162](162-browse-edit-and-confirm-life-events.md), [170](170-pause-and-resume-a-bot.md) |
| [185](185-handle-an-unavailable-credential-store.md) | Handle an unavailable credential store | Handle an unavailable credential store | 0.5 | 14 | [125](125-pause-proactive-work-when-the-agent-is-signed-out-or-at-its-limit.md), [179](179-replace-a-rejected-tutti-token.md) |
| [186](186-keep-the-design-system-intact.md) | Keep the design system intact | Choose a light or dark theme | 0.5 | 29 | [177](177-use-every-screen-in-a-narrow-or-zoomed-window.md) |
| [187](187-choose-a-light-or-dark-theme.md) | Choose a light or dark theme | Choose a light or dark theme | 0.5 | 15 | [185](185-handle-an-unavailable-credential-store.md) |
| [188](188-ask-for-spending-or-a-sign-up-that-nothing-can-carry-out.md) | Ask for spending or a sign-up that nothing can carry out | Request spending or a sign-up | 0.5 | 17 | [175](175-approve-a-general-job-before-it-runs.md) |
| [189](189-uninstall-tutti-bot.md) | Uninstall Tutti Bot | Uninstall Tutti Bot | 0.5 | 5 | [182](182-upgrade-keeping-data.md) |
| [190](190-let-tutti-hold-schedules-and-workflows-when-it-can.md) | Let Tutti hold schedules and workflows when it can | Let Tutti hold schedules and workflows | 1 | 6 | [102](102-research-at-set-times.md) |

## Waves

- Wave 1: [061](061-register-action-kinds-and-validate-every-proposal.md), [062](062-build-the-prompt-from-separate-sections-with-a-budget.md), [063](063-name-the-key-tests-and-failure-rows-and-keep-doubles-isolated.md), [064](064-check-the-tutti-double-against-the-client-api.md), [068](068-split-the-chat-screen-into-transcript-composer-and-reply-status.md), [072](072-keep-secrets-in-the-macos-keychain.md), [150](150-keep-the-sidecar-closed-plain-and-encrypted.md), [183](183-explain-a-failed-start.md).
- Wave 2: [065](065-hand-each-ended-job-to-a-handler-for-its-purpose.md), [069](069-keep-a-long-chat-quick.md), [073](073-keep-secrets-in-windows-credential-manager.md), [074](074-decide-run-or-ask-by-policy-and-keep-action-states.md), [085](085-build-a-release-package.md), [097](097-edit-a-bots-name-purpose-and-agents-file.md), [098](098-add-goals-to-a-bot.md), [120](120-keep-wake-ups-durable-and-ordered.md).
- Wave 3: [066](066-draft-any-job-from-its-purpose-within-tuttis-limits.md), [070](070-say-why-no-reply-will-follow.md), [075](075-bind-each-approval-to-the-exact-content.md), [081](081-run-heartbeat-checks-silent-when-nothing-changed.md), [086](086-install-on-macos.md), [087](087-install-on-windows.md), [099](099-edit-order-and-remove-goals.md), [130](130-keep-shared-contacts-that-every-bot-can-read.md), [143](143-set-what-needs-approval.md).
- Wave 4: [067](067-run-research-the-bot-proposes-as-a-restricted-tutti-job.md), [071](071-record-how-long-each-chat-reply-takes.md), [076](076-show-waiting-requests-with-their-whole-content.md), [079](079-answer-hows-it-going-from-saved-state.md), [100](100-record-goal-progress-from-the-bot.md), [182](182-upgrade-keeping-data.md).
- Wave 5: [077](077-approve-a-request-on-screen.md), [080](080-ask-for-progress-with-one-button.md), [102](102-research-at-set-times.md), [171](171-check-tutti-bots-health.md), [189](189-uninstall-tutti-bot.md).
- Wave 6: [078](078-show-the-number-of-waiting-requests-on-every-screen.md), [082](082-wake-the-bot-when-its-job-ends-and-post-the-result-in-the-chat.md), [101](101-ask-before-a-bot-changes-a-goal.md), [190](190-let-tutti-hold-schedules-and-workflows-when-it-can.md).
- Wave 7: [083](083-accept-tuttis-signed-callbacks.md), [088](088-show-the-design-system-patterns-and-keep-every-screen-addressed.md), [103](103-extract-memories-after-a-chat-goes-quiet.md), [108](108-make-tainted-outside-actions-ask.md), [127](127-watch-a-price-and-record-each-reading.md).
- Wave 8: [084](084-follow-job-status-live.md), [089](089-say-within-ten-seconds-that-the-host-stopped.md), [104](104-embed-memories-on-this-computer.md), [109](109-ask-before-research-that-follows-outside-text.md), [113](113-mark-and-confirm-goals-made-from-outside-text.md), [128](128-see-watched-items-and-their-prices.md).
- Wave 9: [090](090-check-and-keep-the-tutti-token.md), [094](094-keep-jobs-waiting-for-a-missing-profile-and-say-how-to-add-it.md), [105](105-add-update-or-delete-a-memory-against-similar-ones.md), [110](110-validate-every-boundary-and-hide-internals-in-errors.md), [114](114-decline-a-request.md), [129](129-add-and-stop-watched-items.md), [137](137-list-jobs-with-their-state.md), [178](178-recover-an-expired-sign-in.md).
- Wave 10: [091](091-connect-to-tutti-on-the-setup-screen.md), [092](092-pause-on-a-rejected-token-and-honour-retry-after.md), [095](095-show-the-connection-and-profiles-on-settings.md), [106](106-recall-only-this-bots-memories.md), [111](111-start-processes-without-a-shell.md), [115](115-ask-again-when-the-content-changes.md), [118](118-store-mail-settings-and-send-over-tls.md), [138](138-open-a-jobs-detail.md), [147](147-retry-once-and-tell-the-owner-when-an-answer-stays-unusable.md), [151](151-pair-whatsapp.md), [172](172-write-safe-diagnostic-logs-for-14-days.md).
- Wave 11: [093](093-state-what-leaves-the-computer-before-the-first-job.md), [096](096-record-the-containment-check-before-any-research.md), [107](107-never-recall-a-deleted-memory.md), [112](112-keep-data-on-this-computer-and-load-nothing-from-elsewhere.md), [116](116-expire-an-unanswered-request.md), [119](119-send-an-approved-email.md), [139](139-cancel-a-job.md), [148](148-keep-step-and-daily-limits-across-restarts.md), [152](152-save-each-delivery-and-send-it-once.md), [180](180-catch-up-after-memory-indexing-fails.md).
- Wave 12: [117](117-show-expired-requests.md), [121](121-reload-unfinished-work-at-start.md), [124](124-ride-out-a-tutti-outage.md), [134](134-choose-watched-folders.md), [140](140-see-what-a-bot-remembers.md), [144](144-record-every-action-for-review.md), [153](153-show-what-was-not-delivered.md), [154](154-chat-with-bots-on-whatsapp.md), [156](156-set-up-email-notices-on-the-channels-screen.md).
- Wave 13: [122](122-mark-a-send-with-an-unknown-outcome-and-never-repeat-it.md), [125](125-pause-proactive-work-when-the-agent-is-signed-out-or-at-its-limit.md), [135](135-wake-a-bot-when-a-new-file-settles.md), [136](136-set-steps-daily-calls-and-approval-lifetime-for-a-bot.md), [141](141-correct-a-memory.md), [145](145-read-and-filter-the-action-log.md), [173](173-measure-host-performance.md), [174](174-have-photos-edited-from-copies.md), [179](179-replace-a-rejected-tutti-token.md), [181](181-settle-a-job-send-whose-outcome-is-unknown.md).
- Wave 14: [123](123-lose-and-duplicate-nothing-at-any-crash-point.md), [126](126-try-an-unclear-send-again-only-with-a-new-approval.md), [142](142-delete-a-memory-from-the-screen.md), [146](146-open-one-action-log-entry.md), [149](149-report-a-stalled-job-once.md), [157](157-send-notices-by-email-while-whatsapp-is-disconnected.md), [164](164-hold-a-meeting-with-two-bots.md), [170](170-pause-and-resume-a-bot.md), [185](185-handle-an-unavailable-credential-store.md).
- Wave 15: [131](131-keep-entities-and-life-events-and-ask-before-deleting.md), [155](155-decide-a-request-on-whatsapp.md), [187](187-choose-a-light-or-dark-theme.md).
- Wave 16: [132](132-wake-follow-up-bots-for-birthdays-and-renewals.md), [175](175-approve-a-general-job-before-it-runs.md).
- Wave 17: [133](133-add-contacts-and-due-events-to-the-prompt.md), [158](158-browse-and-search-contacts.md), [188](188-ask-for-spending-or-a-sign-up-that-nothing-can-carry-out.md).
- Wave 18: [159](159-add-edit-and-confirm-contacts.md).
- Wave 19: [160](160-delete-a-shared-record.md).
- Wave 20: [161](161-browse-edit-and-confirm-entities.md), [176](176-use-every-screen-by-keyboard-and-screen-reader.md).
- Wave 21: [162](162-browse-edit-and-confirm-life-events.md).
- Wave 22: [163](163-confirm-details-from-untrusted-sources-before-they-are-trusted.md), [184](184-delete-a-bot.md).
- Wave 23: [165](165-write-one-minutes-record-when-a-meeting-ends.md).
- Wave 24: [166](166-remember-a-meeting-separately-for-each-bot.md).
- Wave 25: [167](167-skip-a-bot-that-has-reached-its-limit.md).
- Wave 26: [168](168-start-a-meeting-and-follow-its-turns.md).
- Wave 27: [169](169-end-a-meeting-and-read-its-minutes.md).
- Wave 28: [177](177-use-every-screen-in-a-narrow-or-zoomed-window.md).
- Wave 29: [186](186-keep-the-design-system-intact.md).

## The six tests of architecture section 11

| Issue | Test | File |
| --- | --- | --- |
| [081](081-run-heartbeat-checks-silent-when-nothing-changed.md) | `A_heartbeat_with_no_changes_makes_no_model_call` | `tests/TuttiBot.Host.Tests/HeartbeatTests.cs` |
| [075](075-bind-each-approval-to-the-exact-content.md) | `An_action_set_to_ask_reaches_no_handler_without_a_matching_approval` | `tests/TuttiBot.Host.Tests/ApprovalGateTests.cs` |
| [106](106-recall-only-this-bots-memories.md) | `One_bot_cannot_recall_another_bots_memories` | `tests/TuttiBot.Host.Tests/MemoryIsolationTests.cs` |
| [123](123-lose-and-duplicate-nothing-at-any-crash-point.md) | `A_restart_at_each_stage_of_an_action_loses_and_duplicates_nothing` | `tests/TuttiBot.Host.Tests/CrashMatrixTests.cs` |
| [108](108-make-tainted-outside-actions-ask.md) | `A_research_page_with_hostile_instructions_causes_no_outside_action` | `tests/TuttiBot.Host.Tests/HostileContentTests.cs` |
| [107](107-never-recall-a-deleted-memory.md) | `A_deleted_memory_is_not_recalled` | `tests/TuttiBot.Host.Tests/DeletedMemoryTests.cs` |

## The six failure rows

| Issue | Test | File |
| --- | --- | --- |
| [124](124-ride-out-a-tutti-outage.md) | `An_outage_is_reported_once_and_the_job_is_created_once_after_it` | `tests/TuttiBot.Host.Tests/OutageTests.cs` |
| [125](125-pause-proactive-work-when-the-agent-is-signed-out-or-at-its-limit.md) | `While_signed_out_no_proactive_job_is_sent_and_messages_are_kept` | `tests/TuttiBot.Host.Tests/AgentStateTests.cs` |
| [147](147-retry-once-and-tell-the-owner-when-an-answer-stays-unusable.md) | `A_second_unusable_answer_tells_the_owner_and_no_third_job_is_sent` | `tests/TuttiBot.Host.Tests/InvalidAnswerTests.cs` |
| [121](121-reload-unfinished-work-at-start.md) | `With_Tutti_down_at_start_the_UI_answers_and_checks_are_retried` | `tests/TuttiBot.Host.Tests/RestartTests.cs` |
| [157](157-send-notices-by-email-while-whatsapp-is-disconnected.md) | `A_notice_due_while_disconnected_goes_by_email_once_without_a_code` | `tests/TuttiBot.Host.Tests/WhatsAppDownTests.cs` |
| [180](180-catch-up-after-memory-indexing-fails.md) | `Without_the_model_the_bot_still_answers_and_later_indexes` | `tests/TuttiBot.Host.Tests/EmbeddingUnavailableTests.cs` |

## Installers

- macOS: [086](086-install-on-macos.md), then upgrade [182](182-upgrade-keeping-data.md) and uninstall [189](189-uninstall-tutti-bot.md).
- Windows: [087](087-install-on-windows.md), sharing the same upgrade and uninstall items. Both build on the release package [085](085-build-a-release-package.md) and are tested with temporary folders, fakes and dry runs only.

## Already built

These criteria were delivered with their tests by the foundation, so no issue repeats them.

| Criteria | Tests |
| --- | --- |
| L2-013 AC6 | `ThreadTests.cs` |
| L2-029 AC1 | `TuttiEngineClientTests.cs`, `ThreadTests.cs` |
| L2-046 AC2, AC5, AC6 | `SidecarTests.cs`, `RestartDelayTests.cs` |
| L2-049 AC1–AC6 | `SignInTests.cs` |
| L2-057 AC3, AC4 | `StartTests.cs` |
| L2-073 AC1, AC4 | `DependencyTests.cs`, `SourceTests.cs` |
| L2-074 AC1–AC3 | `MigrationTests.cs` |

## Gaps closed before planning UI work

The requirements, detailed designs, mocks and design system were compared. Mocks were added for confirming marked goals, entities and life events, the entity drawer, the default bot that cannot be deleted, the watch interval and target price, and the checked CLI. [ADR 0023](../adr/0023-choices-the-delivery-plan-makes.md) records the choices. No new design-system component is needed.

## Requirement coverage

Each acceptance criterion and the issues that deliver it. "Built" means the foundation already delivers and tests it.

| Requirement | Criteria and issues |
| --- | --- |
| L2-001 Create and manage bots | AC1, AC2, AC5: [097](097-edit-a-bots-name-purpose-and-agents-file.md); AC3: [170](170-pause-and-resume-a-bot.md); AC4: [184](184-delete-a-bot.md) |
| L2-002 Agents file and purpose | AC1, AC4: [097](097-edit-a-bots-name-purpose-and-agents-file.md); AC2: [108](108-make-tainted-outside-actions-ask.md); AC3: [062](062-build-the-prompt-from-separate-sections-with-a-budget.md), [097](097-edit-a-bots-name-purpose-and-agents-file.md) |
| L2-003 Goals | AC1, AC2: [098](098-add-goals-to-a-bot.md), [099](099-edit-order-and-remove-goals.md); AC3: [101](101-ask-before-a-bot-changes-a-goal.md); AC4: [100](100-record-goal-progress-from-the-bot.md); AC5, AC6: [098](098-add-goals-to-a-bot.md) |
| L2-004 Heartbeat checks | AC1, AC2, AC3, AC4: [081](081-run-heartbeat-checks-silent-when-nothing-changed.md) |
| L2-005 What the checks detect | AC1: [082](082-wake-the-bot-when-its-job-ends-and-post-the-result-in-the-chat.md); AC2: [149](149-report-a-stalled-job-once.md); AC3: [135](135-wake-a-bot-when-a-new-file-settles.md); AC4: [127](127-watch-a-price-and-record-each-reading.md), [132](132-wake-follow-up-bots-for-birthdays-and-renewals.md) |
| L2-006 Event watchers | AC1, AC3: [135](135-wake-a-bot-when-a-new-file-settles.md); AC2: [083](083-accept-tuttis-signed-callbacks.md); AC4: [134](134-choose-watched-folders.md), [135](135-wake-a-bot-when-a-new-file-settles.md) |
| L2-007 Durable wake queue, one at a time | AC1, AC2, AC3, AC4: [120](120-keep-wake-ups-durable-and-ordered.md) |
| L2-008 Scheduled research times | AC1, AC2, AC3, AC4, AC5: [102](102-research-at-set-times.md) |
| L2-009 Context assembly | AC1, AC2, AC4: [062](062-build-the-prompt-from-separate-sections-with-a-budget.md); AC3: [062](062-build-the-prompt-from-separate-sections-with-a-budget.md), [113](113-mark-and-confirm-goals-made-from-outside-text.md); AC5: [133](133-add-contacts-and-due-events-to-the-prompt.md); AC6: [062](062-build-the-prompt-from-separate-sections-with-a-budget.md), [113](113-mark-and-confirm-goals-made-from-outside-text.md), [163](163-confirm-details-from-untrusted-sources-before-they-are-trusted.md); AC7: [127](127-watch-a-price-and-record-each-reading.md) |
| L2-010 Thinking step and answer validation | AC1: [066](066-draft-any-job-from-its-purpose-within-tuttis-limits.md); AC2, AC3, AC4: [147](147-retry-once-and-tell-the-owner-when-an-answer-stays-unusable.md) |
| L2-011 Steps per wake-up | AC1, AC3: [148](148-keep-step-and-daily-limits-across-restarts.md); AC2, AC4: [136](136-set-steps-daily-calls-and-approval-lifetime-for-a-bot.md) |
| L2-012 Daily call limit | AC1, AC2, AC4: [148](148-keep-step-and-daily-limits-across-restarts.md); AC3: [079](079-answer-hows-it-going-from-saved-state.md); AC5: [136](136-set-steps-daily-calls-and-approval-lifetime-for-a-bot.md) |
| L2-013 Chats and messages | AC1, AC3, AC4, AC8: [068](068-split-the-chat-screen-into-transcript-composer-and-reply-status.md); AC2: [120](120-keep-wake-ups-durable-and-ordered.md); AC5: [070](070-say-why-no-reply-will-follow.md), [170](170-pause-and-resume-a-bot.md); AC6: built; AC7: [070](070-say-why-no-reply-will-follow.md) |
| L2-014 Answer "How's it going?" | AC1, AC3: [079](079-answer-hows-it-going-from-saved-state.md); AC2: [082](082-wake-the-bot-when-its-job-ends-and-post-the-result-in-the-chat.md); AC4: [079](079-answer-hows-it-going-from-saved-state.md), [080](080-ask-for-progress-with-one-button.md); AC5: [080](080-ask-for-progress-with-one-button.md) |
| L2-015 Save every message | AC1: [103](103-extract-memories-after-a-chat-goes-quiet.md); AC2: [180](180-catch-up-after-memory-indexing-fails.md) |
| L2-016 Extract after a quiet period | AC1, AC2, AC3, AC4, AC5, AC6, AC7: [103](103-extract-memories-after-a-chat-goes-quiet.md) |
| L2-017 Compare with existing memories | AC1, AC2, AC3, AC4, AC5: [105](105-add-update-or-delete-a-memory-against-similar-ones.md) |
| L2-018 Store memories with local vectors | AC1, AC2, AC3: [104](104-embed-memories-on-this-computer.md) |
| L2-019 Recall before the model is called | AC1, AC2: [106](106-recall-only-this-bots-memories.md); AC3: [180](180-catch-up-after-memory-indexing-fails.md) |
| L2-020 One bot cannot recall another's memories | AC1, AC2, AC3: [106](106-recall-only-this-bots-memories.md); AC4: [140](140-see-what-a-bot-remembers.md) |
| L2-021 View and correct memories | AC1: [140](140-see-what-a-bot-remembers.md); AC2, AC4: [141](141-correct-a-memory.md); AC3: [180](180-catch-up-after-memory-indexing-fails.md); AC5: [140](140-see-what-a-bot-remembers.md), [141](141-correct-a-memory.md) |
| L2-022 Delete memories | AC1: [107](107-never-recall-a-deleted-memory.md), [142](142-delete-a-memory-from-the-screen.md); AC2, AC4: [107](107-never-recall-a-deleted-memory.md); AC3, AC5: [142](142-delete-a-memory-from-the-screen.md) |
| L2-023 Contacts, entities and life events | AC1: [130](130-keep-shared-contacts-that-every-bot-can-read.md); AC2: [131](131-keep-entities-and-life-events-and-ask-before-deleting.md), [162](162-browse-edit-and-confirm-life-events.md); AC3: [130](130-keep-shared-contacts-that-every-bot-can-read.md), [158](158-browse-and-search-contacts.md); AC4: [132](132-wake-follow-up-bots-for-birthdays-and-renewals.md); AC5: [159](159-add-edit-and-confirm-contacts.md); AC6: [130](130-keep-shared-contacts-that-every-bot-can-read.md), [161](161-browse-edit-and-confirm-entities.md), [162](162-browse-edit-and-confirm-life-events.md), [163](163-confirm-details-from-untrusted-sources-before-they-are-trusted.md); AC7: [158](158-browse-and-search-contacts.md), [159](159-add-edit-and-confirm-contacts.md), [160](160-delete-a-shared-record.md), [161](161-browse-edit-and-confirm-entities.md), [162](162-browse-edit-and-confirm-life-events.md) |
| L2-024 Read shared data through defined queries | AC1, AC2, AC3, AC5: [130](130-keep-shared-contacts-that-every-bot-can-read.md); AC4: [131](131-keep-entities-and-life-events-and-ask-before-deleting.md) |
| L2-025 Meetings and minutes | AC1: [164](164-hold-a-meeting-with-two-bots.md); AC2: [165](165-write-one-minutes-record-when-a-meeting-ends.md), [169](169-end-a-meeting-and-read-its-minutes.md); AC3: [166](166-remember-a-meeting-separately-for-each-bot.md), [184](184-delete-a-bot.md); AC4: [167](167-skip-a-bot-that-has-reached-its-limit.md); AC5: [166](166-remember-a-meeting-separately-for-each-bot.md); AC6: [165](165-write-one-minutes-record-when-a-meeting-ends.md); AC7: [164](164-hold-a-meeting-with-two-bots.md), [165](165-write-one-minutes-record-when-a-meeting-ends.md); AC8: [168](168-start-a-meeting-and-follow-its-turns.md); AC9: [168](168-start-a-meeting-and-follow-its-turns.md), [169](169-end-a-meeting-and-read-its-minutes.md) |
| L2-026 Watchlists | AC1, AC2, AC3: [127](127-watch-a-price-and-record-each-reading.md); AC4: [127](127-watch-a-price-and-record-each-reading.md), [129](129-add-and-stop-watched-items.md); AC5: [128](128-see-watched-items-and-their-prices.md); AC6: [128](128-see-watched-items-and-their-prices.md), [129](129-add-and-stop-watched-items.md) |
| L2-027 Sign in to Tutti with its own token | AC1: [090](090-check-and-keep-the-tutti-token.md), [091](091-connect-to-tutti-on-the-setup-screen.md); AC2: [092](092-pause-on-a-rejected-token-and-honour-retry-after.md), [179](179-replace-a-rejected-tutti-token.md); AC3: [090](090-check-and-keep-the-tutti-token.md); AC4: [092](092-pause-on-a-rejected-token-and-honour-retry-after.md); AC5: [064](064-check-the-tutti-double-against-the-client-api.md); AC6: [091](091-connect-to-tutti-on-the-setup-screen.md), [093](093-state-what-leaves-the-computer-before-the-first-job.md), [179](179-replace-a-rejected-tutti-token.md) |
| L2-028 Create jobs | AC1, AC4, AC5, AC6, AC8: [066](066-draft-any-job-from-its-purpose-within-tuttis-limits.md); AC2: [065](065-hand-each-ended-job-to-a-handler-for-its-purpose.md), [067](067-run-research-the-bot-proposes-as-a-restricted-tutti-job.md); AC3: [066](066-draft-any-job-from-its-purpose-within-tuttis-limits.md), [175](175-approve-a-general-job-before-it-runs.md); AC7: [083](083-accept-tuttis-signed-callbacks.md), [084](084-follow-job-status-live.md) |
| L2-029 Create each job once | AC1: built; AC2, AC3, AC4: [181](181-settle-a-job-send-whose-outcome-is-unknown.md) |
| L2-030 Follow jobs | AC1, AC2, AC3: [084](084-follow-job-status-live.md); AC4, AC6: [065](065-hand-each-ended-job-to-a-handler-for-its-purpose.md); AC5: [139](139-cancel-a-job.md); AC7: [137](137-list-jobs-with-their-state.md), [138](138-open-a-jobs-detail.md) |
| L2-031 Signed callbacks | AC1, AC2, AC3, AC4: [083](083-accept-tuttis-signed-callbacks.md) |
| L2-032 Native workflows and schedules | AC1, AC2, AC3: [190](190-let-tutti-hold-schedules-and-workflows-when-it-can.md) |
| L2-033 Actions in a fixed shape | AC1, AC2, AC3, AC4: [061](061-register-action-kinds-and-validate-every-proposal.md) |
| L2-034 Policy | AC1: [074](074-decide-run-or-ask-by-policy-and-keep-action-states.md), [188](188-ask-for-spending-or-a-sign-up-that-nothing-can-carry-out.md); AC2, AC3: [074](074-decide-run-or-ask-by-policy-and-keep-action-states.md); AC4: [074](074-decide-run-or-ask-by-policy-and-keep-action-states.md), [108](108-make-tainted-outside-actions-ask.md); AC5: [143](143-set-what-needs-approval.md) |
| L2-035 Action states | AC1, AC3, AC4: [074](074-decide-run-or-ask-by-policy-and-keep-action-states.md); AC2: [074](074-decide-run-or-ask-by-policy-and-keep-action-states.md), [077](077-approve-a-request-on-screen.md), [114](114-decline-a-request.md); AC5: [076](076-show-waiting-requests-with-their-whole-content.md) |
| L2-036 Approval tied to exact content | AC1, AC5: [075](075-bind-each-approval-to-the-exact-content.md); AC2: [075](075-bind-each-approval-to-the-exact-content.md), [115](115-ask-again-when-the-content-changes.md); AC3: [075](075-bind-each-approval-to-the-exact-content.md), [077](077-approve-a-request-on-screen.md); AC4: [075](075-bind-each-approval-to-the-exact-content.md), [114](114-decline-a-request.md), [116](116-expire-an-unanswered-request.md); AC6: [076](076-show-waiting-requests-with-their-whole-content.md) |
| L2-037 Approvals expire | AC1: [116](116-expire-an-unanswered-request.md), [117](117-show-expired-requests.md); AC2, AC3: [116](116-expire-an-unanswered-request.md); AC4: [136](136-set-steps-daily-calls-and-approval-lifetime-for-a-bot.md); AC5: [117](117-show-expired-requests.md) |
| L2-038 Unclear outcomes are not repeated | AC1, AC2: [122](122-mark-a-send-with-an-unknown-outcome-and-never-repeat-it.md); AC3, AC4: [126](126-try-an-unclear-send-again-only-with-a-new-approval.md) |
| L2-039 The host performs outside actions | AC1: [067](067-run-research-the-bot-proposes-as-a-restricted-tutti-job.md), [119](119-send-an-approved-email.md); AC2: [119](119-send-an-approved-email.md); AC3: [188](188-ask-for-spending-or-a-sign-up-that-nothing-can-carry-out.md); AC4: [174](174-have-photos-edited-from-copies.md) |
| L2-040 Action log | AC1: [144](144-record-every-action-for-review.md), [146](146-open-one-action-log-entry.md); AC2: [061](061-register-action-kinds-and-validate-every-proposal.md), [144](144-record-every-action-for-review.md); AC3, AC6: [145](145-read-and-filter-the-action-log.md); AC4: [144](144-record-every-action-for-review.md); AC5: [184](184-delete-a-bot.md) |
| L2-041 Screens and navigation | AC1: [088](088-show-the-design-system-patterns-and-keep-every-screen-addressed.md), [178](178-recover-an-expired-sign-in.md); AC2: [088](088-show-the-design-system-patterns-and-keep-every-screen-addressed.md); AC3: [078](078-show-the-number-of-waiting-requests-on-every-screen.md); AC4: [089](089-say-within-ten-seconds-that-the-host-stopped.md); AC5: [177](177-use-every-screen-in-a-narrow-or-zoomed-window.md) |
| L2-042 Approval screen | AC1, AC4: [076](076-show-waiting-requests-with-their-whole-content.md); AC2, AC3: [075](075-bind-each-approval-to-the-exact-content.md), [077](077-approve-a-request-on-screen.md) |
| L2-043 Design system use | AC1, AC2, AC3, AC6: [186](186-keep-the-design-system-intact.md); AC4: [088](088-show-the-design-system-patterns-and-keep-every-screen-addressed.md); AC5: [187](187-choose-a-light-or-dark-theme.md) |
| L2-044 Responsive layout | AC1, AC2: [177](177-use-every-screen-in-a-narrow-or-zoomed-window.md); AC3: [076](076-show-waiting-requests-with-their-whole-content.md), [177](177-use-every-screen-in-a-narrow-or-zoomed-window.md) |
| L2-045 Route messages | AC1: [154](154-chat-with-bots-on-whatsapp.md); AC2, AC4: [152](152-save-each-delivery-and-send-it-once.md); AC3: [152](152-save-each-delivery-and-send-it-once.md), [153](153-show-what-was-not-delivered.md); AC5: [153](153-show-what-was-not-delivered.md) |
| L2-046 WhatsApp sidecar | AC1, AC7: [151](151-pair-whatsapp.md); AC2, AC5, AC6: built; AC3, AC4: [150](150-keep-the-sidecar-closed-plain-and-encrypted.md) |
| L2-047 WhatsApp chat and approvals | AC1, AC2: [154](154-chat-with-bots-on-whatsapp.md); AC3, AC4, AC5, AC6: [155](155-decide-a-request-on-whatsapp.md) |
| L2-048 Email | AC1: [118](118-store-mail-settings-and-send-over-tls.md); AC2, AC3, AC4, AC5: [119](119-send-an-approved-email.md); AC6: [156](156-set-up-email-notices-on-the-channels-screen.md) |
| L2-049 Loopback only, with session and CSRF protection | AC1: [112](112-keep-data-on-this-computer-and-load-nothing-from-elsewhere.md); AC2, AC3, AC4, AC5, AC6: built; AC7: [089](089-say-within-ten-seconds-that-the-host-stopped.md) |
| L2-050 Secrets in the credential store | AC1: [072](072-keep-secrets-in-the-macos-keychain.md), [073](073-keep-secrets-in-windows-credential-manager.md), [090](090-check-and-keep-the-tutti-token.md), [156](156-set-up-email-notices-on-the-channels-screen.md); AC2: [150](150-keep-the-sidecar-closed-plain-and-encrypted.md); AC3: [072](072-keep-secrets-in-the-macos-keychain.md), [073](073-keep-secrets-in-windows-credential-manager.md), [185](185-handle-an-unavailable-credential-store.md) |
| L2-051 Restricted profiles for models that read untrusted text | AC1: [067](067-run-research-the-bot-proposes-as-a-restricted-tutti-job.md), [174](174-have-photos-edited-from-copies.md); AC2: [094](094-keep-jobs-waiting-for-a-missing-profile-and-say-how-to-add-it.md), [095](095-show-the-connection-and-profiles-on-settings.md); AC3, AC4: [096](096-record-the-containment-check-before-any-research.md); AC5: [095](095-show-the-connection-and-profiles-on-settings.md) |
| L2-052 Untrusted content causes no outside action | AC1, AC3: [108](108-make-tainted-outside-actions-ask.md); AC2: [109](109-ask-before-research-that-follows-outside-text.md); AC4: [067](067-run-research-the-bot-proposes-as-a-restricted-tutti-job.md); AC5: [067](067-run-research-the-bot-proposes-as-a-restricted-tutti-job.md), [131](131-keep-entities-and-life-events-and-ask-before-deleting.md); AC6: [108](108-make-tainted-outside-actions-ask.md), [175](175-approve-a-general-job-before-it-runs.md) |
| L2-053 Data stays local except where stated | AC1, AC5: [093](093-state-what-leaves-the-computer-before-the-first-job.md); AC2, AC3, AC4: [112](112-keep-data-on-this-computer-and-load-nothing-from-elsewhere.md) |
| L2-054 Input validation | AC1, AC2, AC4: [110](110-validate-every-boundary-and-hide-internals-in-errors.md); AC3: [111](111-start-processes-without-a-shell.md) |
| L2-055 Install and start on Windows | AC1, AC2, AC3: [087](087-install-on-windows.md); AC4: [182](182-upgrade-keeping-data.md); AC5: [189](189-uninstall-tutti-bot.md) |
| L2-056 Install and start on macOS | AC1, AC2, AC3: [086](086-install-on-macos.md); AC4: [182](182-upgrade-keeping-data.md), [189](189-uninstall-tutti-bot.md) |
| L2-057 Start with the owner's session | AC1: [086](086-install-on-macos.md), [087](087-install-on-windows.md); AC2: [120](120-keep-wake-ups-durable-and-ordered.md); AC3, AC4: [183](183-explain-a-failed-start.md) |
| L2-058 Failure: Tutti is stopped | AC1, AC2, AC3, AC4: [124](124-ride-out-a-tutti-outage.md) |
| L2-059 Failure: agent CLI signed out or at its limit | AC1, AC2, AC3, AC4, AC5: [125](125-pause-proactive-work-when-the-agent-is-signed-out-or-at-its-limit.md) |
| L2-060 Failure: invalid JSON from the model | AC1, AC2, AC3, AC4: [147](147-retry-once-and-tell-the-owner-when-an-answer-stays-unusable.md) |
| L2-061 Failure: host restarts | AC1, AC2: [121](121-reload-unfinished-work-at-start.md); AC3: [102](102-research-at-set-times.md), [121](121-reload-unfinished-work-at-start.md) |
| L2-062 No loss and no duplicate at any stage | AC1, AC2, AC3: [123](123-lose-and-duplicate-nothing-at-any-crash-point.md) |
| L2-063 Failure: WhatsApp disconnects | AC1, AC2, AC3, AC4, AC5: [157](157-send-notices-by-email-while-whatsapp-is-disconnected.md) |
| L2-064 Failure: embedding model unavailable | AC1, AC2, AC3, AC4: [180](180-catch-up-after-memory-indexing-fails.md) |
| L2-065 Keyboard and focus | AC1, AC2, AC3, AC4, AC5: [176](176-use-every-screen-by-keyboard-and-screen-reader.md) |
| L2-066 Perception, reflow and motion | AC1, AC2, AC3, AC4, AC5: [177](177-use-every-screen-in-a-narrow-or-zoomed-window.md) |
| L2-067 Names, errors and announcements | AC1, AC2, AC4: [176](176-use-every-screen-by-keyboard-and-screen-reader.md); AC3: [078](078-show-the-number-of-waiting-requests-on-every-screen.md), [080](080-ask-for-progress-with-one-button.md), [176](176-use-every-screen-by-keyboard-and-screen-reader.md) |
| L2-068 Host performance | AC1, AC2, AC3, AC4, AC5: [173](173-measure-host-performance.md) |
| L2-069 UI performance | AC1, AC2: [069](069-keep-a-long-chat-quick.md); AC3: [068](068-split-the-chat-screen-into-transcript-composer-and-reply-status.md); AC4: [069](069-keep-a-long-chat-quick.md), [177](177-use-every-screen-in-a-narrow-or-zoomed-window.md) |
| L2-070 Measure the chat reply delay | AC1, AC2: [071](071-record-how-long-each-chat-reply-takes.md); AC3, AC4, AC5: [171](171-check-tutti-bots-health.md) |
| L2-071 Test doubles | AC1: [064](064-check-the-tutti-double-against-the-client-api.md); AC2, AC3, AC4: [063](063-name-the-key-tests-and-failure-rows-and-keep-doubles-isolated.md) |
| L2-072 The tests that matter most | AC1, AC4: [063](063-name-the-key-tests-and-failure-rows-and-keep-doubles-isolated.md); AC2: [075](075-bind-each-approval-to-the-exact-content.md), [081](081-run-heartbeat-checks-silent-when-nothing-changed.md), [106](106-recall-only-this-bots-memories.md), [107](107-never-recall-a-deleted-memory.md), [108](108-make-tainted-outside-actions-ask.md), [123](123-lose-and-duplicate-nothing-at-any-crash-point.md); AC3: [121](121-reload-unfinished-work-at-start.md), [124](124-ride-out-a-tutti-outage.md), [125](125-pause-proactive-work-when-the-agent-is-signed-out-or-at-its-limit.md), [147](147-retry-once-and-tell-the-owner-when-an-answer-stays-unusable.md), [157](157-send-notices-by-email-while-whatsapp-is-disconnected.md), [180](180-catch-up-after-memory-indexing-fails.md) |
| L2-073 Solution layout and processes | AC1, AC4: built; AC2: [085](085-build-a-release-package.md); AC3: [085](085-build-a-release-package.md), [183](183-explain-a-failed-start.md); AC5: [111](111-start-processes-without-a-shell.md) |
| L2-074 Local data store | AC1, AC2, AC3: built; AC4: [184](184-delete-a-bot.md) |
| L2-075 Health and diagnostic logs | AC1, AC4: [171](171-check-tutti-bots-health.md); AC2, AC3: [172](172-write-safe-diagnostic-logs-for-14-days.md) |
