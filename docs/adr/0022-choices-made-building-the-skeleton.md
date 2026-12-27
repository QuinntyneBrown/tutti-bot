# ADR 0022: Choices made building the skeleton

- Status: proposed by an agent
- Date: 2026-12-27

## Context

Building the running skeleton needed choices that the architecture and the detailed designs leave open, and in
two places showed that a design could not be followed as written.

## Decisions

| # | Choice | Reason |
| --- | --- | --- |
| 1 | `style-src` allows `'self'` and a nonce made for each response of the application's page. The [sign-in design](../detailed-designs/security/sign-in-and-secrets/README.md) names `'self'` alone. | Angular adds component styles as `style` elements. A nonce permits those and nothing else; scripts stay `'self'`. |
| 2 | The built page has no `<base>` element. Asset addresses are absolute and the router is given its base. | The design's `base-uri 'none'` blocks the element. |
| 3 | Services and endpoints are found by reflection through `IServiceModule` and `IEndpointModule`, and each web feature owns its routes file. | A new feature adds files and edits no shared composition file, so patches rarely collide. |
| 4 | Agent answers are validated with JsonSchema.Net 7.4.0. | The answer is defined by a JSON schema that Tutti also receives. |
| 5 | The host reads unfinished jobs on a timer. It serves no callback yet, and drafts set none. | Polling is needed anyway; a callback only shortens the wait. |
| 6 | Until the Windows and macOS credential stores exist, the product has a store that refuses every request. There is no file fallback. | The product must not keep a secret in a file (`L2-050`). It cannot reach Tutti or WhatsApp yet. |
| 7 | Sidecar events carry a `type` of `message`, `status` or `qr`. The host answers a message `503` until routing to bots exists. | One route needs a discriminator, and an accepted message must not be lost. |
| 8 | The host starts `node` from the path, and the sidecar only when its script is present. The installer will save the Node path, and the Windows job object comes with it. | There is no installer yet. Closing standard input already ends the sidecar with the host. |
| 9 | The component library gains `styles/headings.scss` with the design system's page headings. | The application may declare no font or colour, and the library had no heading style. |
| 10 | The web application adds `@angular/router` and `qrcode-generator` 2.0.4; tests add `selfsigned` 5.5.0 and `@axe-core/playwright`. | Routing, the pairing code, a test certificate made for each run, and the accessibility check. |
