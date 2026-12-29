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

## Filing work

Copy [the template](TEMPLATE.md) to a numbered Markdown file and link it below.
Start at 191 and never reuse a number. Keep one field per line. Use Open or
Completed for Status, Epic or Slice for Type, the exact journey name for Journey
and a numeric estimate in days for Effort. Only slices contribute to journey totals.
Record a blocker in Notes and leave the issue open until its criteria pass.

## Index

- [191 Concurrent retry](191-concurrent-retry.md)
- [192 Comparison fixture](192-comparison-fixture.md)
- [193 Platform fixtures](193-platform-fixtures.md)
- [194 Decide one exact request by WhatsApp](194-decide-one-exact-request-by-whatsapp.md)
- [195 Save and test notice settings without exposing credentials](195-save-and-test-notice-settings-without-exposing-credentials.md)
- [196 Keep notices available through a sidecar outage](196-keep-notices-available-through-a-sidecar-outage.md)
- [225 Owner communications](225-owner-communications.md)
- [197 Search contacts and edit or remove a selected contact](197-search-contacts-and-edit-or-remove-a-selected-contact.md)
- [198 Manage shared entities and dated life events](198-manage-shared-entities-and-dated-life-events.md)
- [199 Require owner confirmation before trusting imported details](199-require-owner-confirmation-before-trusting-imported-details.md)
- [200 Run isolated meeting turns and skip unavailable participants](200-run-isolated-meeting-turns-and-skip-unavailable-participants.md)
- [201 Finalize minutes once and extract private participant memories](201-finalize-minutes-once-and-extract-private-participant-memories.md)
- [202 Follow a live meeting and revisit its minutes](202-follow-a-live-meeting-and-revisit-its-minutes.md)
- [226 Shared information and meetings](226-shared-information-and-meetings.md)
- [203 Pause a bot and coalesce missed work on resume](203-pause-a-bot-and-coalesce-missed-work-on-resume.md)
- [204 Show service health and reply timings](204-show-service-health-and-reply-timings.md)
- [205 Retain redacted diagnostic events for fourteen days](205-retain-redacted-diagnostic-events-for-fourteen-days.md)
- [206 Measure idle work, recall, startup and API latency at scale](206-measure-idle-work-recall-startup-and-api-latency-at-scale.md)
- [227 Bot operation and diagnostics](227-bot-operation-and-diagnostics.md)
- [207 Isolate photo inputs and preserve originals](207-isolate-photo-inputs-and-preserve-originals.md)
- [208 Gate arbitrary jobs on the exact approved prompt](208-gate-arbitrary-jobs-on-the-exact-approved-prompt.md)
- [228 Controlled actions](228-controlled-actions.md)
- [209 Recover a session at the current screen](209-recover-a-session-at-the-current-screen.md)
- [210 Resume waiting work after replacing a rejected token](210-resume-waiting-work-after-replacing-a-rejected-token.md)
- [211 Recover deferred indexing and surface incomplete recall](211-recover-deferred-indexing-and-surface-incomplete-recall.md)
- [212 Reconcile uncertain job creation across retry windows](212-reconcile-uncertain-job-creation-across-retry-windows.md)
- [213 Exercise safe upgrades and schema rollback in temporary folders](213-exercise-safe-upgrades-and-schema-rollback-in-temporary-folders.md)
- [214 Erase a bot while retaining shared history](214-erase-a-bot-while-retaining-shared-history.md)
- [215 Report credential failures and recover without plaintext storage](215-report-credential-failures-and-recover-without-plaintext-storage.md)
- [229 Recovery and lifecycle](229-recovery-and-lifecycle.md)
- [216 Persist the owner’s theme selection](216-persist-the-owner-s-theme-selection.md)
- [217 Explain spending and signup requests without performing them](217-explain-spending-and-signup-requests-without-performing-them.md)
- [218 Preview removal and preserve owner data by default](218-preview-removal-and-preserve-owner-data-by-default.md)
- [219 Exercise scoped native scheduling and local fallback with doubles](219-exercise-scoped-native-scheduling-and-local-fallback-with-doubles.md)
- [220 Verify containment and minimal research prompts for all job purposes](220-verify-containment-and-minimal-research-prompts-for-all-job-purposes.md)
- [221 Check executable boundaries and solution layout](221-check-executable-boundaries-and-solution-layout.md)
- [230 Settings and engine capabilities](230-settings-and-engine-capabilities.md)
- [222 Verify keyboard navigation, focus and screen reader feedback](222-verify-keyboard-navigation-focus-and-screen-reader-feedback.md)
- [223 Verify reflow, zoom and motion on every screen](223-verify-reflow-zoom-and-motion-on-every-screen.md)
- [224 Check component, token and theme consistency across routes](224-check-component-token-and-theme-consistency-across-routes.md)
- [231 Accessible Tutti screens](231-accessible-tutti-screens.md)
- [232 Release the research result while the host is stopped](232-stop-before-result.md)
- [233 Normalize CRLF line endings in detailed-design checker](233-normalize-crlf-in-detailed-design-checker.md)
- [234 Register money.spend and account.signup action kinds and refusal handler](234-register-money-spend-and-account-signup-kinds.md)
- [235 Wire photos.edit action kind, staging copies, and hash verification](235-wire-photos-edit-action-and-hash-verification.md)
- [236 Wire job.run general job action kind with exact approved prompt](236-wire-job-run-general-job-action.md)
- [237 Add Pause/Resume bot controls and verify paused chat notice](237-pause-resume-bots-ui-and-paused-chat-notice.md)
- [238 Add bot deletion dialog and verify redacted action log](238-add-bot-delete-dialog-and-redacted-log-e2e.md)
- [239 Verify research-time containment gate and minimal research prompts](239-verify-research-time-containment-gate-and-minimal-prompt.md)
- [240 Preserve current screen across expired sign-in recovery](240-preserve-current-screen-on-session-recovery.md)
- [241 Add Settings UI to replace a rejected Tutti token](241-add-settings-replace-token-dialog.md)
- [242 Implement backend deferred memory indexing catch-up and status reporting](242-backend-deferred-memory-indexing.md)
- [243 Surface delayed indexing count and incomplete recall in UI](243-surface-delayed-indexing-in-ui.md)
- [244 Add uncertain job send reconciliation and owner resolution endpoints](244-uncertain-job-send-resolution-endpoints.md)
- [245 Add Jobs UI controls to resolve uncertain sends](245-add-jobs-ui-uncertain-send-controls.md)
- [246 Surface unavailable credential store failures without plaintext leaks](246-surface-unavailable-credential-store.md)
- [247 Add upgrade and uninstall options to Windows installer](247-windows-installer-upgrade-and-uninstall.md)
- [248 Add upgrade and uninstall options to macOS installer](248-macos-installer-upgrade-and-uninstall.md)
- [249 Add native schedules and workflows support behind IEngineClient](249-native-engine-schedules-and-workflows-client.md)
- [250 Add native schedule and workflow coordinator with fallback parity](250-native-schedule-workflow-coordinator-parity.md)
- [251 Verify OS theme following, toggle persistence, and brand lockup](251-theme-preference-persistence-and-brand-e2e.md)
- [252 Verify keyboard navigation, focus management, and screen reader feedback](252-keyboard-and-screen-reader-accessibility-e2e.md)
- [253 Verify responsive reflow across all widths, zoom, and reduced motion](253-responsive-reflow-zoom-and-reduced-motion-e2e.md)
- [254 Show profiles and limits on Health screen and verify health E2E](254-complete-health-screen-profiles-and-limits.md)
- [255 Expand performance suite to cover all ADR 0011 targets](255-adr-0011-performance-benchmark-suite.md)
- [256 Verify approve an action journey end to end](256-verify-approve-an-action.md)
- [257 Verify check how work is going journey end to end](257-verify-check-how-work-is-going.md)
- [258 Verify create or rename a bot journey end to end](258-verify-create-or-rename-a-bot.md)
- [259 Verify give a bot direction journey end to end](259-verify-give-a-bot-direction.md)
- [260 Verify decline an action journey end to end](260-verify-decline-an-action.md)
- [261 Verify approve changed content again journey end to end](261-verify-approve-changed-content-again.md)
- [262 Verify find a request expired journey end to end](262-verify-find-a-request-expired.md)
- [263 Verify send an email journey end to end](263-verify-send-an-email.md)
- [264 Verify resume after a restart journey end to end](264-verify-resume-after-a-restart.md)
- [265 Verify ride out a Tutti outage journey end to end](265-verify-ride-out-a-tutti-outage.md)
- [266 Verify restore a signed-out or limited agent journey end to end](266-verify-restore-a-signed-out-or-limited-agent.md)
- [267 Verify watch a price or item journey end to end](267-verify-watch-a-price-or-item.md)
- [268 Verify be reminded of follow-ups journey end to end](268-verify-be-reminded-of-follow-ups.md)
- [269 Verify act on new files journey end to end](269-verify-act-on-new-files.md)
- [270 Verify set research times, folders and limits journey end to end](270-verify-set-research-times-folders-and-limits.md)
- [271 Verify set what needs approval journey end to end](271-verify-set-what-needs-approval.md)
- [272 Verify learn of an unusable model answer journey end to end](272-verify-learn-of-an-unusable-model-answer.md)
- [273 Verify reach a usage limit journey end to end](273-verify-reach-a-usage-limit.md)
- [274 Verify hear about a stalled job journey end to end](274-verify-hear-about-a-stalled-job.md)
- [275 Verify set up WhatsApp journey end to end](275-verify-set-up-whatsapp.md)
- [276 Verify chat on WhatsApp journey end to end](276-verify-chat-on-whatsapp.md)
- [277 Reconcile L2 specs, estimates, and verify 100% journey completion](277-reconcile-l2-estimates-and-full-verification.md)
