namespace TuttiBot.Domain.Records;

/// <summary>A company, school or other thing that is not a person.</summary>
/// <param name="Kind">What it is, such as "Car insurance".</param>
public sealed record Entity(
    Guid Id, string Name, string Kind, FollowUp? FollowUp, Guid? WrittenBy, string Source, DateTimeOffset WrittenAt, bool Untrusted = false)
    : SharedRecord(Id, FollowUp, WrittenBy, Source, WrittenAt, Untrusted)
{
    public const int NameLength = 200;
    public const int KindLength = 200;
}
