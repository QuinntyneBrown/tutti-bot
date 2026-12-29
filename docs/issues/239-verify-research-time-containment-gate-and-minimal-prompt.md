# 239 Verify research-time containment gate and minimal research prompts

**Status:** Completed

**Type:** Slice

**Journey:** Withstand hostile content

**Effort:** 0.25

## Goal

Verify that scheduled research-time wake-ups never send a research job until the containment check is recorded in Settings, and that research prompts contain only the question and watched item fields.

## Links

- [L2-051](../specs/L2.md#l2-051-restricted-profiles-for-models-that-read-untrusted-text)
- [L2-052](../specs/L2.md#l2-052-untrusted-content-causes-no-outside-action)
- [contain-untrusted-content design](../detailed-designs/actions/contain-untrusted-content/README.md)

## Acceptance criteria

- [x] L2-051 AC3 — Given no recorded containment check, when a scheduled research time arrives and the bot proposes `research.run`, then no research job is sent and the owner is told why.
- [x] L2-051 AC1 — Every restricted model purpose (`Think`, `Extract`, `Compare`, `Minutes`, `Research`) carries its matching `agent:` capability (covered by `ControlledActionsTests`).
- [x] L2-052 AC4 — Research job prompts hold only the question and watched item fields, with no memory, contact, chat, or secret (covered by `ResearchJobTests`).

## Definition of done

- [x] Check requirements and trace coverage.
- [x] Verify journey mapping.
- [ ] Check affected Magic Patterns states — N/A: backend containment verification only.
- [ ] Check HTML mocks in both themes — N/A: no UI change.
- [ ] Verify component and token reuse — N/A: no UI change.
- [x] Review detailed design.
- [x] Demonstrate a failing acceptance test, implement and run npm test.
- [x] Update requirements, issue and epic.

## Notes

`L2-051 AC4` is explicitly a manual CLI check performed by the owner outside automated tests per `L2.md` and `AGENTS.md`.

Verified: `ControlledActionsTests` (10/10), `ResearchTimesTests` & `ResearchJobTests` (11/11).
