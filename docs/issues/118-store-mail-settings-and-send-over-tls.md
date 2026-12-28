# 118 Store mail settings and send over TLS

**Status:** Completed

**Type:** Slice

**Journey:** Send an email

**Effort:** 1

## Goal

The host saves SMTP settings, keeps the password only in the credential store and sends only over valid TLS.

## Links

- Parent epic [018 — Send an email](018-send-an-email.md).
- Depends on [090](090-check-and-keep-the-tutti-token.md), [104](104-embed-memories-on-this-computer.md).
- Requirements: [L2](../specs/L2.md) L2-048 AC1.
- Design: [design: channels/route-and-email](../detailed-designs/channels/route-and-email/README.md).
- Mocks: none named; this item adds no new screen state.

## Files likely to change

- `src/TuttiBot.Host/Features/Channels/EmailSettingsEndpoints.cs` (new)
- `src/TuttiBot.Application/Email/EmailSettings.cs` (new)
- `src/TuttiBot.Application/Email/IMailSender.cs` (new)
- `src/TuttiBot.Infrastructure/Email/SmtpMailSender.cs` (new)
- `src/TuttiBot.Infrastructure/Email/EmailModule.cs` (new)
- `src/TuttiBot.Infrastructure/TuttiBot.Infrastructure.csproj`
- `tests/fakes/fake-smtp.mjs`
- `tests/TuttiBot.Host.Tests/EmailSettingsTests.cs` (new)

## Acceptance test to write first

- File: `tests/TuttiBot.Host.Tests/EmailSettingsTests.cs`
- Test: `The_password_is_stored_only_in_the_credential_store`
- Expected failure before the change: there is no email route.

## Cases

- Page objects: none; checked at the code or host boundary.
- Success: A test message reaches the fake server over TLS.
- Failure: A server without valid TLS gets nothing and the reason is returned.
- Recovery: After a failed connection the next save and test succeed.

## Acceptance criteria

- [x] The test above was seen to fail for that reason, with the route taken out again, and now passes.
- [x] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [x] L2-048 AC1: Given email settings saved, when the password is stored, then it is only in the credential store.
- [x] `npm ci` and `npm test` pass (run where IPv6 is absent, so the two IPv6 cases of `StartFailureTests` could not run).
- [x] The change is UTF-8 text, tests included, with no binary file. It is 32 KiB: it was committed directly, so the 24 KiB limit for patches passed between jobs was not needed.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
