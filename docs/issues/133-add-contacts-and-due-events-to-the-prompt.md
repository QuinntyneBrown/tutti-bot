# 133 Add contacts and due events to the prompt

**Status:** Completed

**Type:** Slice

**Journey:** Be reminded of follow-ups

**Effort:** 0.5

## Goal

Named contacts and follow-ups or life events due within 14 days are in the prompt by a defined query.

## Links

- Parent epic [024 — Be reminded of follow-ups](024-be-reminded-of-follow-ups.md).
- Depends on [132](132-wake-follow-up-bots-for-birthdays-and-renewals.md).
- Requirements: [L2](../specs/L2.md) L2-009 AC5.
- Design: [design: wake-cycle/think](../detailed-designs/wake-cycle/think/README.md), [design: records/shared-records](../detailed-designs/records/shared-records/README.md).
- Mocks: none named; this item adds no new screen state.

## Files likely to change

- `src/TuttiBot.Application/Records/RecordsSection.cs` (new)
- `src/TuttiBot.Application/Records/RecordQueryCatalog.cs`
- `src/TuttiBot.Application/Records/RecordsModule.cs`
- `tests/TuttiBot.Host.Tests/DueContextTests.cs` (new)

## Acceptance test to write first

- File: `tests/TuttiBot.Host.Tests/DueContextTests.cs`
- Test: `A_birthday_in_13_days_is_in_the_prompt_and_one_in_15_is_not`
- Expected failure before the change: no section exists.

## Cases

- Page objects: none; checked at the code or host boundary.
- Success: A named contact's record is included.
- Failure: With none due nothing is added.
- Recovery: A restart builds the same prompt.

## Acceptance criteria

- [x] The test above was seen to fail for that reason and now passes.
- [x] The success, failure and recovery cases each have a test with a `// Traces to: L2-nnn` comment.
- [x] L2-009 AC5: Given contacts named in the message or changes and follow-ups or life events due within 14 days, when the prompt is built, then a defined query adds them.
- [x] `npm ci` and `npm test` pass (run where IPv6 is absent, so the two IPv6 cases of `StartFailureTests` could not run).
- [x] The change is a UTF-8 text patch of at most 24 KiB, tests included, with no binary file.

## Notes

Change only this issue's `Status`; `docs/journeys.md` and the epic's tick are updated at merge.
