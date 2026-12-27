# 172 Write safe diagnostic logs for 14 days

**Status:** Open

**Type:** Operations

**Journey:** Check Tutti Bot's health

**Effort:** 0.5

## Goal

Logs carry IDs, no secret or text, and roll after 14 days.

## Links

- Parent epic [044 — Check Tutti Bot's health](044-check-tutti-bots-health.md).
- Depends on [110](110-validate-every-boundary-and-hide-internals-in-errors.md).
- Requirements: [L2](../specs/L2.md) L2-075 AC2, AC3.
- Design: [design: platform/recovery](../detailed-designs/platform/recovery/README.md), [design: security/sign-in-and-secrets](../detailed-designs/security/sign-in-and-secrets/README.md).
- Mocks: none named; this item adds no new screen state.

## Files likely to change

- `src/TuttiBot.Infrastructure/Logging/RollingFileLogger.cs` (new)
- `src/TuttiBot.Infrastructure/Logging/LoggingModule.cs` (new)
- `src/TuttiBot.Host/TuttiBotHost.cs`
- `tests/TuttiBot.Host.Tests/LoggingTests.cs` (new)

## Acceptance test to write first

- File: `tests/TuttiBot.Host.Tests/LoggingTests.cs`
- Test: `Logs_hold_no_secret_or_message_text`
- Expected failure before the change: there is no file log.

## Cases

- Page objects: none; checked at the code or host boundary.
- Success: Entries have time, level and IDs.
- Failure: Synthetic secrets and message text are absent.
- Recovery: Files older than 14 days are removed while the action log stays.

## Acceptance criteria

- [ ] The test above was seen to fail for that reason and now passes.
- [ ] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [ ] L2-075 AC2: Given any log entry, when written, then it has time, level and, where they apply, bot, wake-up, action and job IDs, and no secret, message text or memory text.
- [ ] L2-075 AC3: Given 14 days, when logs roll, then older diagnostic logs are removed while the action log is kept.
- [ ] `npm ci` and `npm test` pass.
- [ ] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
