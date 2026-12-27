# Test scenarios: Build the web application on the design system

Design: [README.md](README.md). Levels and shared fixtures are in [testing.md](../../testing.md).

## L2-041: Screens and navigation

| Scenario | AC | Level | Arrange and act | Expected |
| --- | --- | --- | --- | --- |
| TS-041-1 | 1 | E | Signed in, follow every navigation item and then open each address directly | Each screen is reachable and has its own address |
| TS-041-2 | 2 | E | For each page, return no data, delay the answer, then fail it | The empty, loading and error patterns of the design system show |
| TS-041-3 | 3 | E | With two open requests, visit every screen | The count 2 is visible and links to Approvals |
| TS-041-4 | 4 | E | Stop the test host, then start it | The banner appears within 10 s and clears by itself |
| TS-041-5 | 5 | E | Run the shared viewport check of [testing.md](../../testing.md#viewport-check) on every screen | No sideways scroll at 360, 576, 768, 992 and 1200 px; navigation, page actions and the approval count are visible, unclipped and operable |

## L2-042: Approval screen

| Scenario | AC | Level | Arrange and act | Expected |
| --- | --- | --- | --- | --- |
| TS-042-1 | 1 | E | Open a request with a long recipient, price and text | All is shown; no element is clipped or has an ellipsis |
| TS-042-2 | 2 | E | Change the content after display, then select Approve | Nothing runs; the new request is shown |
| TS-042-3 | 3 | E | Double-select Approve and repeat the call | One execution |
| TS-042-4 | 4 | E | Run the shared viewport check of [testing.md](../../testing.md#viewport-check) on Approvals | No sideways scroll at 360, 576, 768, 992 and 1200 px; list, detail, Approve and Decline are visible, unclipped and operable |

## L2-043: Design system use

| Scenario | AC | Level | Arrange and act | Expected |
| --- | --- | --- | --- | --- |
| TS-043-1 | 1 | I | Run `npm test`; then change one copied file without a reason | Passes; the change fails the source check |
| TS-043-2 | 2 | I | Run `check-app-styles.mjs` over the app | No colour, font or type size; a planted one fails |
| TS-043-3 | 3 | E | Read the lockup | The library lockup reads "tutti bot" and is named "Tutti Bot" |
| TS-043-4 | 4 | A | Check component folders, class names and `package.json` | Three files each; BEM; no utility framework |
| TS-043-5 | 5 | E | Load with light preference, dark preference and none; choose a theme and reload | Follows the system, dark by default; the choice survives |
| TS-043-6 | 6 | E | Run the shared viewport check of [testing.md](../../testing.md#viewport-check) on every screen in both themes | No sideways scroll at 360, 576, 768, 992 and 1200 px; every control are visible, unclipped and operable |

## L2-044: Responsive layout

| Scenario | AC | Level | Arrange and act | Expected |
| --- | --- | --- | --- | --- |
| TS-044-1 | 1 | E | Open every screen at 320, 575, 576, 767, 768, 991, 992, 1199, 1200 and 2560 px | No sideways scroll |
| TS-044-2 | 2 | E | Open each two-panel screen at 575 px | Panels stack |
| TS-044-3 | 3 | E | Open list and detail screens at 992 px | Both panels are visible |

## L2-065: Keyboard and focus

| Scenario | AC | Level | Arrange and act | Expected |
| --- | --- | --- | --- | --- |
| TS-065-1 | 1 | E | Do chat, approve, decline, correct and delete with the keyboard only | Each completes |
| TS-065-2 | 2 | E | Open each dialog, tab around, press Escape | Focus enters, stays, closes and returns to the trigger |
| TS-065-3 | 3 | E | Tab through each screen and take a screenshot of each focused control | The design system ring is visible and unobscured |
| TS-065-4 | 4 | E | Measure the box of every pointer target | At least 24 by 24 CSS pixels |
| TS-065-5 | 5 | E | Run the shared viewport check of [testing.md](../../testing.md#viewport-check) on every screen with a focused control | No sideways scroll at 360, 576, 768, 992 and 1200 px; controls and focus rings are visible, unclipped and operable |

## L2-066: Perception, reflow and motion

| Scenario | AC | Level | Arrange and act | Expected |
| --- | --- | --- | --- | --- |
| TS-066-1 | 1 | E | Run the contrast checks in both themes, script and axe | Text 4.5:1, large and non-text 3:1 |
| TS-066-2 | 2 | E | List every status element | Each has text or an icon with text |
| TS-066-3 | 3 | E | Open each screen at 320 px and at 200% text size | No loss and no two-way scrolling |
| TS-066-4 | 4 | E | Emulate reduced motion | No non-essential animation runs |
| TS-066-5 | 5 | E | Run the shared viewport check of [testing.md](../../testing.md#viewport-check) on every screen | No sideways scroll at 360, 576, 768, 992 and 1200 px; status labels and controls are visible, unclipped and operable |

## L2-067: Names, errors and announcements

| Scenario | AC | Level | Arrange and act | Expected |
| --- | --- | --- | --- | --- |
| TS-067-1 | 1 | E | Run `@axe-core/playwright` with WCAG 2.2 AA tags on each screen state | No violation |
| TS-067-2 | 2 | E | Submit each form with an invalid field | Text error, linked to the field and announced |
| TS-067-3 | 3 | E | Receive a reply, a request and a failure while typing | Announced politely; focus does not move |
| TS-067-4 | 4 | E | Run the shared viewport check of [testing.md](../../testing.md#viewport-check) on every screen with errors shown | No sideways scroll at 360, 576, 768, 992 and 1200 px; fields and their messages are visible, unclipped and operable |

## L2-069: UI performance

| Scenario | AC | Level | Arrange and act | Expected |
| --- | --- | --- | --- | --- |
| TS-069-1 | 1 | E | With a warm host, open the UI and time the first usable screen | Within 2 s |
| TS-069-2 | 2 | E | Seed 10,000 messages; open the chat and type | At most 50 load first; typing shows within 100 ms |
| TS-069-3 | 3 | E | Time a send until the sent mark | Within 1 s |
| TS-069-4 | 4 | E | Run the shared viewport check of [testing.md](../../testing.md#viewport-check) on Chat with a long history | No sideways scroll at 360, 576, 768, 992 and 1200 px; transcript and composer are visible, unclipped and operable |
