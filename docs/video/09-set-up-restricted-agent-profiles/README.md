# 09 · Set up restricted agent profiles

## Audience and outcome

For an owner setting up Tutti Bot on Windows. The film answers how to configure both tutti profiles and record the containment check. It follows the approved script and shows the local setup, the expected result, and a check the owner can repeat.

## Scope and limitations

The local host and test UI use TuttiBot.TestHost with the repository's loopback Tutti double and synthetic records. No live Tutti service, real credential, email, or message appears. Installation evidence is a dry run; containment evidence is an explicitly synthetic fixture. The films contain no captions or subtitle track.

## Sources

- Issue: `docs/issues/220-verify-containment-and-minimal-research-prompts-for-all-job-purposes.md`
- Architecture: `docs/architecture.md#8-security`
- Capture test: `tests/e2e/journeys/settings-profiles.spec.ts` — settings lists both profiles with their instructions at every width; `tests/e2e/journeys/containment.spec.ts` — recording all four checks turns research on
- Code excerpt: `src/TuttiBot.Application/Research/ContainmentRecord.cs` lines 39–40 (Save persists the record and publishes a health change)
- Approved record: `direction.json`; narration: `script.md`

## Visual assets

- Test captures: `profiles-closed.png`, `profiles-open.png`, `manual-check.png`, `three-ready.png`, `three-checks.png`, `checks-ready.png`, `record-retry.png`, `research-on.png`
- Other visuals: renderer-native flow, exchange, terminal, title, and end slides from the approved `slides.json`.

## Review

The project capture test passed with synthetic data. The rendered timing sheet and frames are in [run-sheet.md](run-sheet.md) and `frames/`. The approved plan is retained unchanged in `direction.json`.
