# Where this design system comes from

Tutti Bot uses Tutti's design system. It is copied from Tutti, not designed here.

| Item | Value |
| --- | --- |
| Source | <https://github.com/QuinntyneBrown/tutti>, branch `main` |
| Commit | `c85fea32979c484e124f28d5d008757b0d20cf39` |
| Record | [source-manifest.json](source-manifest.json): a SHA-256 of every copied file at that commit |

## Copied paths

| In Tutti | Here |
| --- | --- |
| `docs/design-system/` | `docs/design-system/` |
| `LICENSE` | `docs/design-system/LICENSE` |
| `frontend/projects/components/` (components, styles, fonts setup, icons) | `src/tutti-bot-web/projects/components/` |
| `LICENSE` | `src/tutti-bot-web/projects/components/LICENSE` |

The package name stays `@tutti/components`. The icons are Lucide icons (ISC licence), as
`icon/icon.ts` notes. Inter and JetBrains Mono come from the same `@fontsource` packages as in
Tutti, which carry their own licences.

## Differences

Each file that differs from the source has a row: its path, the first 12 characters of its current
SHA-256 (or `removed`) and the reason. This file and `source-manifest.json` belong to Tutti Bot and
need no row.

Tutti Bot changes the product name, and adds the components its screens need and Tutti lacks.
Tokens, themes, Tutti's stylesheet and Tutti's components are unchanged. Strings that mean Tutti the job engine, such as the callback status
messages, keep that name. The theme is remembered under Tutti's storage key, which is separate
for each application's address.

| File | Recorded as | Why |
| --- | --- | --- |
| `src/tutti-bot-web/projects/components/src/lib/disclosure/disclosure.html` | `5cb6d066c406` | Tutti’s design system defines `.disclosure` and its library had no component for it; Tutti Bot’s mocks use it |
| `src/tutti-bot-web/projects/components/src/lib/disclosure/disclosure.scss` | `25333a0f5958` | Tutti’s design system defines `.disclosure` and its library had no component for it; Tutti Bot’s mocks use it |
| `src/tutti-bot-web/projects/components/src/lib/disclosure/disclosure.spec.host.html` | `2173d9539a2e` | Tutti’s design system defines `.disclosure` and its library had no component for it; Tutti Bot’s mocks use it |
| `src/tutti-bot-web/projects/components/src/lib/disclosure/disclosure.spec.ts` | `29b16c7a8110` | Tutti’s design system defines `.disclosure` and its library had no component for it; Tutti Bot’s mocks use it |
| `src/tutti-bot-web/projects/components/src/lib/disclosure/disclosure.ts` | `f37420edfb96` | Tutti’s design system defines `.disclosure` and its library had no component for it; Tutti Bot’s mocks use it |
| `src/tutti-bot-web/projects/components/src/lib/icon/icons/registry.ts` | `83cac0351fb9` | It lists the icons of the Tutti Bot screens. |
| `src/tutti-bot-web/projects/components/src/lib/icon/icons/tutti-bot.ts` | `d11b26d2b5f1` | Added: the Lucide icons that the mocks of Tutti Bot draw and Tutti lacks. |
| `src/tutti-bot-web/projects/components/src/lib/inline-status/inline-status.html` | `77cd6175dd59` | Tutti’s design system defines `.inline-status` and its library had no component for it; Tutti Bot’s mocks use it on most screens |
| `src/tutti-bot-web/projects/components/src/lib/inline-status/inline-status.scss` | `37610711aa5e` | Tutti’s design system defines `.inline-status` and its library had no component for it; Tutti Bot’s mocks use it on most screens |
| `src/tutti-bot-web/projects/components/src/lib/inline-status/inline-status.spec.host.html` | `a8faada2b479` | Tutti’s design system defines `.inline-status` and its library had no component for it; Tutti Bot’s mocks use it on most screens |
| `src/tutti-bot-web/projects/components/src/lib/inline-status/inline-status.spec.ts` | `d8c2c1c6cbb0` | Tutti’s design system defines `.inline-status` and its library had no component for it; Tutti Bot’s mocks use it on most screens |
| `src/tutti-bot-web/projects/components/src/lib/inline-status/inline-status.ts` | `f06111fc35e8` | Tutti’s design system defines `.inline-status` and its library had no component for it; Tutti Bot’s mocks use it on most screens |
| `src/tutti-bot-web/projects/components/src/lib/install-app/install-app.html` | `738802b56329` | Product name: offers to install Tutti Bot. |
| `src/tutti-bot-web/projects/components/src/lib/list-item/list-item.ts` | `843a10a29191` | `wrap` puts the trail below the text where both do not fit, as in the mocks. |
| `src/tutti-bot-web/projects/components/src/lib/list/list.scss` | `3e346d4cf084` | `wrap` puts the trail below the text where both do not fit, as in the mocks. |
| `src/tutti-bot-web/projects/components/src/lib/lockup/lockup.html` | `0cf9534b3ed0` | Product name: the wordmark reads "tutti bot" and is named "Tutti Bot" ([ADR 0005](../adr/0005-product-name-in-the-brand-lockup.md)). |
| `src/tutti-bot-web/projects/components/src/lib/lockup/lockup.spec.ts` | `54d29aebbaf9` | Expects the accessible name "Tutti Bot". |
| `src/tutti-bot-web/projects/components/src/lib/mark/mark.html` | `7fae78007f28` | Product name: the accessible name is "Tutti Bot". |
| `src/tutti-bot-web/projects/components/src/lib/mark/mark.spec.ts` | `6769228768c4` | Expects the accessible name "Tutti Bot". |
| `src/tutti-bot-web/projects/components/src/lib/number-field/number-field.ts` | `4e4d28a80ff7` | A form can put the focus on the field it refuses. |
| `src/tutti-bot-web/projects/components/src/lib/public-feedback.ts` | `5fa07b8f98ba` | Each component has its own folder with three files (AGENTS.md), so `StepItem` moved out of `steps`. Tutti’s design system defines `.inline-status` and its library had no component for it; Tutti Bot’s mocks use it on most screens. Tutti’s design system defines `.disclosure` and its library had no component for it; Tutti Bot’s mocks use it |
| `src/tutti-bot-web/projects/components/src/lib/settings-layout/settings-layout.ts` | `a915bcedc2cc` | Product name: the default home link label is "Tutti Bot home". |
| `src/tutti-bot-web/projects/components/src/lib/step-item/step-item.html` | `576705d98001` | Each component has its own folder with three files (AGENTS.md), so `StepItem` moved out of `steps` |
| `src/tutti-bot-web/projects/components/src/lib/step-item/step-item.scss` | `05483396878c` | Each component has its own folder with three files (AGENTS.md), so `StepItem` moved out of `steps` |
| `src/tutti-bot-web/projects/components/src/lib/step-item/step-item.ts` | `82539a6acb67` | Each component has its own folder with three files (AGENTS.md), so `StepItem` moved out of `steps` |
| `src/tutti-bot-web/projects/components/src/lib/steps/step-item.html` | `removed` | Each component has its own folder with three files (AGENTS.md), so `StepItem` moved out of `steps` |
| `src/tutti-bot-web/projects/components/src/lib/steps/steps.spec.ts` | `d8015897bc45` | Each component has its own folder with three files (AGENTS.md), so `StepItem` moved out of `steps` |
| `src/tutti-bot-web/projects/components/src/lib/steps/steps.ts` | `5fdd1a3169f1` | Each component has its own folder with three files (AGENTS.md), so `StepItem` moved out of `steps` |
| `src/tutti-bot-web/projects/components/src/lib/textarea/textarea.spec.ts` | `52e76cad4989` | The profile's mock shows an over-long text with its count (8,024 / 8,000), and the native `maxlength` cuts it off, so `limit` is shown by the counter only |
| `src/tutti-bot-web/projects/components/src/lib/textarea/textarea.ts` | `08233d365507` | The profile's mock shows an over-long text with its count (8,024 / 8,000), and the native `maxlength` cuts it off, so `limit` is shown by the counter only |
| `src/tutti-bot-web/projects/components/src/lib/top-bar/top-bar.spec.ts` | `f4179fea82c9` | Expects the label "Tutti Bot home". |
| `src/tutti-bot-web/projects/components/src/lib/top-bar/top-bar.ts` | `e1fa700ad272` | Product name: the default home link label is "Tutti Bot home". |
| `docs/design-system/README.md` | `2159d4a99a4c` | Catalogues the additions. |
| `docs/design-system/assets/ds.js` | `f239853bd4e3` | Lists the additions in every page's navigation. |
| `docs/design-system/assets/tutti-bot.css` | `aa64182b521a` | Added: the styles of the additions. |
| `docs/design-system/components/app-shell.html` | `7bd2cdb299f6` | Added: page of the app shell component. |
| `docs/design-system/components/approval-card.html` | `ffa90daf89f6` | Added: page of the approval card component. |
| `docs/design-system/components/centered-screen.html` | `39b6e3b9cd55` | Added: page of the centered screen component. |
| `docs/design-system/components/chat.html` | `491aa3fed870` | Added: page of the chat component. |
| `docs/design-system/components/qr-code.html` | `4d46f01cc778` | Added: page of the qr code component. |
| `docs/design-system/components/selectable-row.html` | `336d07484bab` | Added: page of the selectable row component. |
| `docs/design-system/components/split-view.html` | `27a84e510f7b` | Added: page of the split view component. |
| `docs/design-system/components/wrapping-row.html` | `46e6aae49c7a` | Added: page of the wrapping row component. |
| `docs/design-system/index.html` | `46ccc490c999` | Links the additions. |
| `src/tutti-bot-web/projects/components/src/lib/app-shell/app-shell.html` | `1ad3f2d97b57` | Added: the app shell component. |
| `src/tutti-bot-web/projects/components/src/lib/app-shell/app-shell.scss` | `06f97fef1990` | Added: the app shell component. |
| `src/tutti-bot-web/projects/components/src/lib/app-shell/app-shell.spec.host.html` | `ef0b5f66e134` | Added: the app shell component. |
| `src/tutti-bot-web/projects/components/src/lib/app-shell/app-shell.spec.ts` | `97136c985959` | Added: the app shell component. |
| `src/tutti-bot-web/projects/components/src/lib/app-shell/app-shell.ts` | `005d4a1708be` | Added: the app shell component. |
| `src/tutti-bot-web/projects/components/src/lib/approval-card/approval-actions.ts` | `22119246c568` | Added: the approval card component. |
| `src/tutti-bot-web/projects/components/src/lib/approval-card/approval-answer.ts` | `e85261530205` | Added: the approval card component. |
| `src/tutti-bot-web/projects/components/src/lib/approval-card/approval-card.html` | `326d547ac06b` | Added: the approval card component. It takes no answer while disabled, such as while the host does not answer. |
| `src/tutti-bot-web/projects/components/src/lib/approval-card/approval-card.scss` | `841da615a86f` | Added: the approval card component. |
| `src/tutti-bot-web/projects/components/src/lib/approval-card/approval-card.spec.host.html` | `1e5eac35f7d1` | Added: the approval card component. It takes no answer while disabled, such as while the host does not answer. |
| `src/tutti-bot-web/projects/components/src/lib/approval-card/approval-card.spec.ts` | `99261b42ac95` | Added: the approval card component. It takes no answer while disabled, such as while the host does not answer. |
| `src/tutti-bot-web/projects/components/src/lib/approval-card/approval-card.ts` | `f049fb95bdc2` | Added: the approval card component. It takes no answer while disabled, such as while the host does not answer. |
| `src/tutti-bot-web/projects/components/src/lib/centered-screen/centered-screen.html` | `f0e4b4cd86ae` | Added: the centered screen component. |
| `src/tutti-bot-web/projects/components/src/lib/centered-screen/centered-screen.scss` | `d892c479d6df` | Added: the centered screen component. |
| `src/tutti-bot-web/projects/components/src/lib/centered-screen/centered-screen.spec.host.html` | `aad75cfc2abc` | Added: the centered screen component. |
| `src/tutti-bot-web/projects/components/src/lib/centered-screen/centered-screen.spec.ts` | `021c7c97f344` | Added: the centered screen component. |
| `src/tutti-bot-web/projects/components/src/lib/centered-screen/centered-screen.ts` | `0d18314ee4b9` | Added: the centered screen component. |
| `src/tutti-bot-web/projects/components/src/lib/chat-message/chat-message.html` | `1f92d0417a1d` | Added: the chat message component. It shows a quiet status such as “Saving…”. `list` shows a list in place of the text, for the answer to a progress question. |
| `src/tutti-bot-web/projects/components/src/lib/chat-message/chat-message.scss` | `9ce39c561c55` | Added: the chat message component. It shows a quiet status such as “Saving…”. |
| `src/tutti-bot-web/projects/components/src/lib/chat-message/chat-message.spec.host.html` | `f48e1328bbff` | Added: the chat message component. It shows a quiet status such as “Saving…”. `list` shows a list in place of the text, for the answer to a progress question. |
| `src/tutti-bot-web/projects/components/src/lib/chat-message/chat-message.spec.ts` | `6d09238e5bcd` | Added: the chat message component. It shows a quiet status such as “Saving…”. `list` shows a list in place of the text, for the answer to a progress question. |
| `src/tutti-bot-web/projects/components/src/lib/chat-message/chat-message.ts` | `03cb213f64b8` | Added: the chat message component. It shows a quiet status such as “Saving…”. `list` shows a list in place of the text, for the answer to a progress question. |
| `src/tutti-bot-web/projects/components/src/lib/chat/chat.html` | `77cd6175dd59` | Added: the chat component. |
| `src/tutti-bot-web/projects/components/src/lib/chat/chat.scss` | `51a4300f9f88` | Added: the chat component. |
| `src/tutti-bot-web/projects/components/src/lib/chat/chat.spec.host.html` | `32e8b06d406e` | Added: the chat component. |
| `src/tutti-bot-web/projects/components/src/lib/chat/chat.spec.ts` | `418463cc4b4d` | Added: the chat component. |
| `src/tutti-bot-web/projects/components/src/lib/chat/chat.ts` | `9ffc94d7bec1` | Added: the chat component. |
| `src/tutti-bot-web/projects/components/src/lib/public-tutti-bot.ts` | `c28debc25773` | Added: public API of the additions. |
| `src/tutti-bot-web/projects/components/src/lib/qr-code/qr-code.html` | `59a55c1a8329` | Added: the qr code component. |
| `src/tutti-bot-web/projects/components/src/lib/qr-code/qr-code.scss` | `f1dbec9cb9df` | Added: the qr code component. |
| `src/tutti-bot-web/projects/components/src/lib/qr-code/qr-code.spec.host.html` | `65f898452419` | Added: the qr code component. |
| `src/tutti-bot-web/projects/components/src/lib/qr-code/qr-code.spec.ts` | `1c30136d403e` | Added: the qr code component. |
| `src/tutti-bot-web/projects/components/src/lib/qr-code/qr-code.ts` | `e1263b8d97b4` | Added: the qr code component. |
| `src/tutti-bot-web/projects/components/src/lib/selectable-row/selectable-row.html` | `428cad1938ff` | Added: the selectable row component. A row can end with a clock time or a duration, as the jobs mocks show. |
| `src/tutti-bot-web/projects/components/src/lib/selectable-row/selectable-row.scss` | `6df368a74c9d` | Added: the selectable row component. The time's type and colour. |
| `src/tutti-bot-web/projects/components/src/lib/selectable-row/selectable-row.spec.host.html` | `e5221e84e5c2` | Added: the selectable row component. |
| `src/tutti-bot-web/projects/components/src/lib/selectable-row/selectable-row.spec.ts` | `9ccc66903ece` | Added: the selectable row component. |
| `src/tutti-bot-web/projects/components/src/lib/selectable-row/selectable-row.ts` | `823bd9b488c2` | Added: the selectable row component. A row can end with a clock time or a duration, as the jobs mocks show. |
| `src/tutti-bot-web/projects/components/src/lib/split-view/split-view.html` | `083875191287` | Added: the split view component. |
| `src/tutti-bot-web/projects/components/src/lib/split-view/split-view.scss` | `3c5761ffd31b` | Added: the split view component. |
| `src/tutti-bot-web/projects/components/src/lib/split-view/split-view.spec.host.html` | `dfac94edd482` | Added: the split view component. |
| `src/tutti-bot-web/projects/components/src/lib/split-view/split-view.spec.ts` | `dd0e457d79b0` | Added: the split view component. |
| `src/tutti-bot-web/projects/components/src/lib/split-view/split-view.ts` | `40c5cd64975c` | Added: the split view component. |
| `src/tutti-bot-web/projects/components/src/lib/wrapping-row/wrapping-row.html` | `babfb54dee86` | Added: the wrapping row component. |
| `src/tutti-bot-web/projects/components/src/lib/wrapping-row/wrapping-row.scss` | `036f4692c88f` | Added: the wrapping row component. |
| `src/tutti-bot-web/projects/components/src/lib/wrapping-row/wrapping-row.spec.host.html` | `ce61aa6d839f` | Added: the wrapping row component. |
| `src/tutti-bot-web/projects/components/src/lib/wrapping-row/wrapping-row.spec.ts` | `0136d373018f` | Added: the wrapping row component. |
| `src/tutti-bot-web/projects/components/src/lib/wrapping-row/wrapping-row.ts` | `444c791dc658` | Added: the wrapping row component. |
| `src/tutti-bot-web/projects/components/src/styles/headings.scss` | `185bf3d6dbdb` | Added: the design system's page headings, which Tutti styles only in its application. |
| `src/tutti-bot-web/projects/components/src/public-api.ts` | `c94f656fef4e` | Exports the additions. |

## Additions

| Component | Page | Angular selector |
| --- | --- | --- |
| Chat | [components/chat.html](components/chat.html) | `ol[tutti-chat]`, `li[tutti-chat-message]` |
| Approval card | [components/approval-card.html](components/approval-card.html) | `section[tutti-approval-card]` |
| QR code | [components/qr-code.html](components/qr-code.html) | `tutti-qr-code` |
| Selectable row | [components/selectable-row.html](components/selectable-row.html) | `button[tutti-selectable-row]` |
| Wrapping row | [components/wrapping-row.html](components/wrapping-row.html) | `li[tutti-wrapping-row]` |
| App shell | [components/app-shell.html](components/app-shell.html) | `tutti-app-shell` |
| Split view | [components/split-view.html](components/split-view.html) | `tutti-split-view` |
| Centred screen | [components/centered-screen.html](components/centered-screen.html) | `main[tutti-centered-screen]` |

Their CSS is [assets/tutti-bot.css](assets/tutti-bot.css), linked after `components.css`. It also
holds the classes of Tutti's Error page component, which Tutti styles only in Angular. They use
Tutti's tokens and add none to `tokens.css`. `assets/ds.js` adds the new pages to every page's
navigation, so Tutti's pages are not edited.

## The workspace around the library

`src/tutti-bot-web/` is a minimal Angular workspace for the library. Its files are Tutti Bot's own
adaptations of files in Tutti's `frontend/`, so the check does not compare them.

| Here | From `frontend/` | Necessary difference |
| --- | --- | --- |
| `package.json` | `package.json` | The library's dependencies at the same version ranges, and the router and QR encoder of Tutti Bot's application. No Monaco or Playwright. |
| `package-lock.json` | `package-lock.json` | Reduced by npm to those dependencies, so the shared ones resolve to the versions Tutti locks. |
| `angular.json` | `angular.json` | The `components` library and Tutti Bot's `app`. |
| `tsconfig.json` | `tsconfig.json` | References the library's and the application's projects. |
| `scripts/sync-tokens.mjs` | `scripts/sync-tokens.mjs` | The path to `docs/design-system/` is one level deeper. Its generated header is unchanged, so `_tokens.scss` is too. |
| `.prettierrc`, `.editorconfig` | the same | None. |

Run `npm ci` and `npm test` in the repository root. The root scripts install and test this
workspace.

Tutti Bot's application is in `projects/app`. Its favicon and touch icon are copies of Tutti's brand icons
at the commit above, in `projects/app/public/`. Tutti's web app manifest and service worker are not copied.

## Known limits of the copy

`check_design_system.py` run on this folder alone reports those links as broken, and nothing else.
To check everything, extract Tutti's `docs/` and `frontend/` at the recorded commit into a new
temporary folder, copy this folder and `docs/mocks/` over it, and run the check there:

```sh
tmp=$(mktemp -d)
git -C <tutti> archive <commit above> docs frontend | tar -x -C "$tmp"
cp -R docs/design-system/. "$tmp/docs/design-system/"
mkdir -p "$tmp/docs/mocks" && cp -R docs/mocks/. "$tmp/docs/mocks/"
python3 .claude/skills/extracting-design-systems/scripts/check_design_system.py "$tmp/docs/design-system"
```

Some pages link to files that exist only in Tutti, such as `docs/mocks/`, `docs/specs/`,
`docs/issues/` and the Tutti app. Those links do not resolve here. The pages are left unchanged;
follow the links in the Tutti repository. The pages also load Inter and JetBrains Mono from Google
Fonts, and fall back to system fonts offline.

## The check

`npm test` fails when a copied file is changed, added or removed without a current row under
Differences. It also fails when a row no longer matches its file.

```sh
npm run check:design-system
node scripts/design-system-source.mjs verify-source ~/projects/tutti   # record against Tutti itself
```

## Update from Tutti

Tutti is read-only here. Read its commits; never its working tree.

1. Run `git -C ~/projects/tutti fetch` only if you may write to that clone. Otherwise clone Tutti
   into a new temporary folder and use that path below.
2. Read what changed: `git -C <tutti> diff <commit above> origin/main -- docs/design-system frontend`.
3. Delete the copied folders, then extract the new ones with
   `git -C <tutti> archive origin/main docs/design-system` (keep `SOURCE.md`) and, inside
   `src/tutti-bot-web/`, `git -C <tutti> archive origin/main:frontend projects/components`.
4. Write both `LICENSE` copies from `git -C <tutti> show origin/main:LICENSE`. Bring over changes to
   the workspace files above, then run `npm install` in `src/tutti-bot-web/`.
5. Run `node scripts/design-system-source.mjs record <tutti> origin/main`.
6. Restore the added files from Tutti Bot's history (`git checkout HEAD -- <path>` for each row
   recorded for an added file). Apply the differences below again, update their rows and the commit above, run
   `npm run sync:tokens` in `src/tutti-bot-web/`, then run `npm ci` and `npm test` in the root.
