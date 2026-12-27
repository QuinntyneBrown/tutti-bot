# Designs

Tutti Bot's screen designs live in one Magic Patterns file, **Tutti Bot**, in the owner's account:

<https://www.magicpatterns.com/os/1hJvvC4gt8fV6z378PkHtx>

The link needs the owner's sign-in. The look is [Tutti's design system](design-system/README.md).
*Tutti Peer Network Branding* is the reference for that look: read it, never change it.

## What is in the file

| Frame | Id | What it holds |
| --- | --- | --- |
| Page 1 (page) | `u7LK5CCgDvgNBXcS1HZad4` | Lays out the frames below |
| Sample (design) | `fbZzR1FKqyxmNLX6tAmKwD` | One screen, Overview (`xAEfqvQfQepr7SCv565NoJ`), with synthetic data, placed dark and light |
| Design System (design) | `bj1DWdVYSM2zTXvFKiMnJq` | One screen, Reference (`n8aoEcUjcbYJc8wC83sMi3`): every foundation, component and pattern page |
| How to add a screen (document) | `eEab7dnqCUiB8b1DoepPrc` | The short form of the steps below |

Shared code is under `shared/design-system/`:

| Path | Source |
| --- | --- |
| `tokens/tokens.css`, `assets/*.css` | Byte copies of `docs/design-system/` at the Tutti commit in [SOURCE.md](design-system/SOURCE.md) |
| `reference/` | Generated from the design-system pages at that commit: their content, page styles and token readouts |
| `components/` | React versions of the components that screens use most, with the same markup and class names |
| `index.css`, `useTheme.ts` | The one stylesheet a design imports, and the theme switch |

`components/` covers the lockup and mark, top bar, theme toggle, sync pill, panel, button, text field,
select, switch, badge, banner, dialog, empty state, status tabs, kind tag, status label, status track,
job list and activity feed. Every other component is used by its markup and classes, shown in
Reference.

Inter and JetBrains Mono load from Google Fonts, as the design-system pages do. Icons are Lucide,
from `lucide-react`. Its moon and settings icons differ from the design system's, so `MoonIcon` and
`SettingsIcon` copy them from the pages; compare any new icon the same way. The lockup component
reads "tutti bot"
([ADR 0005](adr/0005-product-name-in-the-brand-lockup.md)); the reference pages still show Tutti's,
as they do here.

## Add a screen

Use the direct file and frame tools. Do not hand the work to MagicOS or its design agent, which
spends credits.

1. Read the project guide (`read_project_guide`) and list the frames (`list_files`).
2. Create the screen with `create_frame`, kind `screen`, with its design as `parent`. For a new
   product area, first create a design on Page 1. Replace a new design's `index.css` with
   `@import '../shared/design-system/index.css';` and remove the Tailwind import.
3. Write the screen's `index.tsx`. Import from `@shared/design-system/components/`, or copy markup and
   classes from Reference. Style with the tokens only, with BEM class names, no utility classes, and
   no new colour, font or type size.
4. Give the screen a `theme` arg, `dark` by default, and call `useTheme(theme)` from
   `@shared/design-system/useTheme`. `system` follows the operating system.
5. Import the screen in its design's `index.tsx` and give it a placement on the page.
6. Run `check`, then `preview_design` in dark and light, at desktop and mobile width. To see a theme,
   pass the `theme` arg to the screen rather than to its design.
7. Call `done`.

## Update the design system

After `docs/design-system/` moves to a new Tutti commit, replace `tokens/` and `assets/` in the file
with byte copies from the new commit, compare their SHA-256 hashes with the repository's, regenerate
`reference/`, and update `components/` to match the changed pages.
