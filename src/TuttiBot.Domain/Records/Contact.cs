namespace TuttiBot.Domain.Records;

public sealed record Contact(
    Guid Id, string Name, string Notes, FollowUp? FollowUp, Guid? WrittenBy, string Source, DateTimeOffset WrittenAt, bool Untrusted = false)
    : SharedRecord(Id, FollowUp, WrittenBy, Source, WrittenAt, Untrusted)
{
    public const int NameLength = 200;
    public const int NotesLength = 2000;
}
