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

Tutti Bot changes the product name and nothing else. Tokens, themes, styles and every other
component are Tutti's. Strings that mean Tutti the job engine, such as the callback status
messages, keep that name. The theme is remembered under Tutti's storage key, which is separate
for each application's address.

| File | Recorded as | Why |
| --- | --- | --- |
| `src/tutti-bot-web/projects/components/src/lib/install-app/install-app.html` | `738802b56329` | Product name: offers to install Tutti Bot. |
| `src/tutti-bot-web/projects/components/src/lib/lockup/lockup.html` | `0cf9534b3ed0` | Product name: the wordmark reads "tutti bot" and is named "Tutti Bot" ([ADR 0005](../adr/0005-product-name-in-the-brand-lockup.md)). |
| `src/tutti-bot-web/projects/components/src/lib/lockup/lockup.spec.ts` | `54d29aebbaf9` | Expects the accessible name "Tutti Bot". |
| `src/tutti-bot-web/projects/components/src/lib/mark/mark.html` | `7fae78007f28` | Product name: the accessible name is "Tutti Bot". |
| `src/tutti-bot-web/projects/components/src/lib/mark/mark.spec.ts` | `6769228768c4` | Expects the accessible name "Tutti Bot". |
| `src/tutti-bot-web/projects/components/src/lib/settings-layout/settings-layout.ts` | `a915bcedc2cc` | Product name: the default home link label is "Tutti Bot home". |
| `src/tutti-bot-web/projects/components/src/lib/top-bar/top-bar.spec.ts` | `f4179fea82c9` | Expects the label "Tutti Bot home". |
| `src/tutti-bot-web/projects/components/src/lib/top-bar/top-bar.ts` | `e1fa700ad272` | Product name: the default home link label is "Tutti Bot home". |

## The workspace around the library

`src/tutti-bot-web/` is a minimal Angular workspace for the library. Its files are Tutti Bot's own
adaptations of files in Tutti's `frontend/`, so the check does not compare them.

| Here | From `frontend/` | Necessary difference |
| --- | --- | --- |
| `package.json` | `package.json` | Only the library's dependencies, at the same version ranges. No app, Monaco or Playwright. |
| `package-lock.json` | `package-lock.json` | Reduced by npm to those dependencies, so they resolve to the versions Tutti locks. |
| `angular.json` | `angular.json` | Only the `components` project. |
| `tsconfig.json` | `tsconfig.json` | References only the library's two projects. |
| `scripts/sync-tokens.mjs` | `scripts/sync-tokens.mjs` | The path to `docs/design-system/` is one level deeper. Its generated header is unchanged, so `_tokens.scss` is too. |
| `.prettierrc`, `.editorconfig` | the same | None. |

Run `npm ci` and `npm test` in the repository root. The root scripts install and test this
workspace.

The brand icons and the web app manifest in Tutti's `frontend/projects/tutti/public/` belong to the
Tutti application, not the library. They are not copied; the Tutti Bot application does not exist
yet.

## Known limits of the copy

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
6. Apply the differences below again, update their rows and the commit above, run
   `npm run sync:tokens` in `src/tutti-bot-web/`, then run `npm ci` and `npm test` in the root.
