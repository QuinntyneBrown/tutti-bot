# 213 Exercise safe upgrades and schema rollback in temporary folders

**Status:** Open

**Type:** Slice

**Journey:** Upgrade Tutti Bot

**Effort:** 2

## Goal

Exercise safe upgrades and schema rollback in temporary folders.

## Links

- Parent epic [229 Recovery and lifecycle](229-recovery-and-lifecycle.md)
- [L2-055](../specs/L2.md#l2-055-install-and-start-on-windows) and [design](../detailed-designs/platform/install-and-start/README.md)
- [L2-056](../specs/L2.md#l2-056-install-and-start-on-macos) and [design](../detailed-designs/platform/install-and-start/README.md)
- [L2-074](../specs/L2.md#l2-074-local-data-store) and [design](../detailed-designs/platform/data-store/README.md)

## Acceptance criteria

- [ ] L2-055 AC4 — Given an upgrade, when run, then data and settings are kept and the database is migrated.
- [ ] L2-056 AC4 — Given an upgrade or uninstall, when run, then data is kept unless the owner asks to remove it.
- [ ] L2-074 AC1 — Given an empty data folder, when the host starts, then the schema is created.
- [ ] L2-074 AC2 — Given an older schema, when the host starts, then it is migrated in a transaction and a failed migration leaves the old data intact and stops the start.
- [ ] L2-074 AC3 — Given a schema newer than the host, when it starts, then it refuses to open it.

## Definition of done

- [ ] Check requirements and trace coverage.
- [ ] Verify journey mapping.
- [ ] Check affected Magic Patterns states.
- [ ] Check HTML mocks in both themes.
- [ ] Verify component and token reuse.
- [ ] Review detailed design.
- [ ] Demonstrate a failing acceptance test, implement and run npm test.
- [ ] Update requirements, issue and epic.

## Notes

Use isolated doubles and synthetic data. Document any inapplicable steps here.
