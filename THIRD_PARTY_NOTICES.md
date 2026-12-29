# Third-party notices

The [Tutti Bot license](LICENSE) covers the project's own code. The following materials carry
their own notices.

| Material | Source and license |
| --- | --- |
| Tutti design system and Angular components | [Source and changes](docs/design-system/SOURCE.md), [design system license](docs/design-system/LICENSE) and [component license](src/tutti-bot-web/projects/components/LICENSE) |
| Inter and JetBrains Mono in the mockups | SIL Open Font License 1.1 for [Inter](docs/mocks/assets/fonts/inter-LICENSE.txt) and [JetBrains Mono](docs/mocks/assets/fonts/jetbrains-mono-LICENSE.txt) |
| Implementing incrementally skill | Addy Osmani, [MIT license](.agents/skills/implementing-incrementally/LICENSE) |
| all-MiniLM-L6-v2 | [Sentence Transformers model](https://huggingface.co/sentence-transformers/all-MiniLM-L6-v2), Apache-2.0. Downloaded separately by [the model script](scripts/fetch-model.mjs). |

For package dependencies, see the [root](package-lock.json), [web app](src/tutti-bot-web/package-lock.json)
and [sidecar](src/whatsapp-sidecar/package-lock.json) npm lockfiles and the
[.NET package versions](Directory.Packages.props). Refer to each package for its license terms.
