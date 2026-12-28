# 198 Manage shared entities and dated life events

**Status:** Completed

**Type:** Slice

**Journey:** Keep shared records

**Effort:** 2

## Goal

Manage shared entities and dated life events.

## Links

- Parent epic [226 Shared information and meetings](226-shared-information-and-meetings.md)
- [L2-023](../specs/L2.md#l2-023-contacts-entities-and-life-events) and [design](../detailed-designs/records/shared-records/README.md)

## Acceptance criteria

- [x] L2-023 AC2 — Given a life event, when saved, then it has a date, a title and the contacts involved, and is listed on each contact.
- [x] L2-023 AC6 — Given a record written from a wake-up that held untrusted text, when saved, then it carries the untrusted mark until the owner confirms it.
- [x] L2-023 AC7 — Given viewport widths of 360 (XS), 576 (SM), 768 (MD), 992 (LG) and 1200 px (XL), when the owner uses the screens for this behaviour, then the page does not scroll sideways and every control is visible, unclipped and operable.

## Definition of done

- [x] Check requirements and trace coverage.
- [x] Verify journey mapping.
- [x] Check affected Magic Patterns states.
- [x] Check HTML mocks in both themes.
- [x] Verify component and token reuse.
- [x] Review detailed design.
- [x] Demonstrate a failing acceptance test, implement and run npm test.
- [x] Update requirements, issue and epic.

## Notes

The journey creates an entity, links a yearly event to a contact, reloads and opens the event from the contact.

The initial shared-records journey found only the placeholder. The [design states](../designs.md),
[records views](../mocks/pages/records/default.html) and [editor](../mocks/dialogs/record-editor/default.html)
use the existing tabs, list, drawer, dialog and form controls. All steps apply.
