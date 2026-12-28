namespace TuttiBot.Domain.Records;

/// <param name="ContactIds">The contacts involved. The event is listed on each.</param>
/// <param name="Yearly">It comes again each year, as a birthday or a renewal does.</param>
public sealed record LifeEvent(
    Guid Id, DateOnly Date, string Title, string Notes, bool Yearly, IReadOnlyList<Guid> ContactIds, FollowUp? FollowUp, Guid? WrittenBy,
    string Source, DateTimeOffset WrittenAt, bool Untrusted = false)
    : SharedRecord(Id, FollowUp, WrittenBy, Source, WrittenAt, Untrusted)
{
    public const int TitleLength = 200;
    public const int NotesLength = 2000;
    public const int MostContacts = 50;
}
