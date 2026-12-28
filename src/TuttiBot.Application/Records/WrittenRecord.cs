using TuttiBot.Domain.Records;

namespace TuttiBot.Application.Records;

/// <summary>What the host itself knows of a record that is written.</summary>
public sealed record WrittenRecord(Guid Id, FollowUp? FollowUp, Guid? WrittenBy, string Source, DateTimeOffset WrittenAt, bool Untrusted);
