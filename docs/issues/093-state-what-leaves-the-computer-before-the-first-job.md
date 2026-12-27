# 093 State what leaves the computer before the first job

**Status:** Open

**Type:** Slice

**Journey:** Connect to Tutti

**Effort:** 0.5

## Goal

Setup explains that prompts go to the AI provider and requires acknowledgement.

## Links

- Parent epic [008 — Connect to Tutti](008-connect-to-tutti.md).
- Depends on [091](091-connect-to-tutti-on-the-setup-screen.md), [092](092-pause-on-a-rejected-token-and-honour-retry-after.md).
- Requirements: [L2](../specs/L2.md) L2-027 AC6; L2-053 AC1, AC5.
- Design: [design: actions/contain-untrusted-content](../detailed-designs/actions/contain-untrusted-content/README.md), [design: engine/send-jobs](../detailed-designs/engine/send-jobs/README.md).
- Mocks: [setup/data](../mocks/pages/setup/data.html), [setup/data-invalid](../mocks/pages/setup/data-invalid.html), [setup/profiles](../mocks/pages/setup/profiles.html), [setup/profiles-checking](../mocks/pages/setup/profiles-checking.html), [setup/profiles-missing](../mocks/pages/setup/profiles-missing.html), [setup/first-bot](../mocks/pages/setup/first-bot.html), [setup/first-bot-invalid](../mocks/pages/setup/first-bot-invalid.html), [setup/finishing](../mocks/pages/setup/finishing.html), [setup/finish-failed](../mocks/pages/setup/finish-failed.html), [setup/done](../mocks/pages/setup/done.html), [setup/error](../mocks/pages/setup/error.html).

## Files likely to change

- `src/TuttiBot.Host/Features/Setup/AcknowledgementEndpoints.cs` (new)
- `src/TuttiBot.Application/Engine/EngineSender.cs`
- `src/tutti-bot-web/projects/app/src/app/features/setup/setup-page/setup-page.ts`
- `src/tutti-bot-web/projects/app/src/app/features/setup/setup-page/setup-page.html`
- `src/tutti-bot-web/projects/app/src/app/features/setup/setup-page/setup-page.scss`
- `src/tutti-bot-web/projects/app/src/app/features/setup/model-step/model-step.ts` (new)
- `src/tutti-bot-web/projects/app/src/app/features/setup/model-step/model-step.html` (new)
- `src/tutti-bot-web/projects/app/src/app/features/setup/model-step/model-step.scss` (new)
- `src/tutti-bot-web/projects/app/src/app/features/setup/setup-api.ts`
- `tests/e2e/pages/setup-page.ts`
- `tests/TuttiBot.Host.Tests/AcknowledgementTests.cs` (new)
- `tests/e2e/journeys/setup-model.spec.ts` (new)

## Acceptance test to write first

- File: `tests/TuttiBot.Host.Tests/AcknowledgementTests.cs`
- Test: `No_job_is_sent_before_the_statement_is_acknowledged`
- Expected failure before the change: jobs are sent.

## Cases

- Page objects: `setup-page.ts`.
- Success: `SetupPage.acknowledge()` then the kept message is sent.
- Failure: Without acknowledgement the request is kept and the chat says why.
- Recovery: A restart keeps the acknowledgement.

## Acceptance criteria

- [ ] The test above was seen to fail for that reason and now passes.
- [ ] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [ ] L2-053 AC1: Given setup, when the owner reaches the model step, then this is stated and must be acknowledged before the first job.
- [ ] L2-053 AC5: The screens this item changes are usable at 360, 576, 768, 992 and 1200 px, with no sideways scroll or clipped control.
- [ ] L2-027 AC6: The screens this item changes are usable at 360, 576, 768, 992 and 1200 px, with no sideways scroll or clipped control.
- [ ] The screen matches the named mock states and passes the accessibility check in both themes.
- [ ] `npm ci` and `npm test` pass.
- [ ] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
