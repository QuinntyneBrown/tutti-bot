# 195 Save and test notice settings without exposing credentials

**Status:** Completed

**Type:** Slice

**Journey:** Set up email notices

**Effort:** 1

## Goal

Save and test notice settings without exposing credentials.

## Links

- Parent epic [225 Owner communications](225-owner-communications.md)
- [L2-048](../specs/L2.md#l2-048-email) and [design](../detailed-designs/channels/route-and-email/README.md)
- [L2-050](../specs/L2.md#l2-050-secrets-in-the-credential-store) and [design](../detailed-designs/security/sign-in-and-secrets/README.md)

## Acceptance criteria

- [x] L2-048 AC6 — Given viewport widths of 360 (XS), 576 (SM), 768 (MD), 992 (LG) and 1200 px (XL), when the owner uses the screens for this behaviour, then the page does not scroll sideways and every control is visible, unclipped and operable.
- [x] L2-050 AC1 — Given a configured product, when its files, database, logs, command lines and UI responses are searched for the synthetic secrets, then none is found.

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

The initial browser test timed out waiting for SMTP server. The [Channels mocks](../mocks/pages/channels/default.html) and [designs](../designs.md) cover the form, failed saves and TLS errors. Use the shared card, form, radio group and message components. EmailSettingsTests checks the credential store and fake SMTP. The email-settings journey exercises both themes and all five widths with a sender that never opens a network connection.
