# How the designs are tested

Each feature folder's `tests.md` gives one scenario for each acceptance criterion of its requirements.
`TS-029-2` is the scenario for the second criterion of `L2-029`. Acceptance tests are written first, fail
before the behaviour exists, and start with `// Traces to: L2-nnn`. The doubles and the test host are in
[test doubles, key tests and host performance](platform/verification/README.md). Browser journeys are in
[browser-journeys.md](browser-journeys.md).

## Levels

| Level | Meaning | Project |
| --- | --- | --- |
| U | unit: one class, no file or network | `tests/TuttiBot.Domain.Tests`, `tests/TuttiBot.Application.Tests`, `vitest` specs beside the Angular code |
| I | integration: real database in a temporary folder, doubles over loopback | `tests/TuttiBot.Infrastructure.Tests`, `tests/TuttiBot.Host.Tests`, `tests/TuttiBot.Performance`, `node --test` for the sidecar and installers |
| A | architecture: inspects assemblies or source | `tests/TuttiBot.Architecture.Tests` |
| E | end to end in Chromium with Playwright, against `TuttiBot.TestHost` | `tests/e2e` |
| M | manual, run by the owner; used only where the requirement says so | none |

## Shared rules

- Every test makes its own temporary folder and takes free loopback ports. Two runs can share one computer.
- Time comes from `FakeTimeProvider`. No test sleeps to wait for a timer.
- All names, addresses, numbers and prices are synthetic. `+15550100001` is the synthetic owner number and
  `example.com` the synthetic mail domain.
- Nothing connects to a live Tutti, WhatsApp or mail server, and no test installs a service.

## Viewport check

`tests/e2e/support/viewports.ts` holds one function, used by every screen scenario that cites this heading.

1. Set the viewport to 360, 576, 768, 992 and 1200 px wide, 800 px high.
2. At each width, open each named screen in the states the scenario names, with long synthetic text: a
   60-character bot name, a 2,000-character purpose and an unbroken 120-character address.
3. Expect `document.documentElement.scrollWidth` to be at most `clientWidth`.
4. For each control of the page object, scroll it into view and expect it visible, inside the viewport
   horizontally, not covered at its centre point, and able to take focus or a trial click.
