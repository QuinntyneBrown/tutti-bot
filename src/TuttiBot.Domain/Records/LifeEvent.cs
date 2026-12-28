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

    /// <summary>The first day from <paramref name="day"/> on that it happens, or null when it is over.</summary>
    public DateOnly? NextFrom(DateOnly day)
    {
        if (!Yearly || Date >= day)
        {
            return Date >= day ? Date : null;
        }

        var thisYear = InYear(day.Year);
        return thisYear >= day ? thisYear : InYear(day.Year + 1);
    }

    /// <summary>A yearly event is followed up as many days before each time as before the first.</summary>
    public override DateOnly? DueBy(DateOnly today)
    {
        if (!Yearly || base.DueBy(today) is not { } first || NextFrom(first) is not { } next)
        {
            return base.DueBy(today);
        }

        var daysBefore = next.DayNumber - first.DayNumber;
        var last = InYear(today.Year + 1).AddDays(-daysBefore);
        for (var year = today.Year; last > today; year--)
        {
            last = InYear(year).AddDays(-daysBefore);
        }

        return last > first ? last : first;
    }

    public override DateOnly? DueIn(DateOnly from, DateOnly to)
    {
        var followUp = base.DueIn(from, to);
        return NextFrom(from) is { } next && next <= to && (followUp is null || next < followUp) ? next : followUp;
    }

    // AddYears turns 29 February into 28 February in a year without it.
    private DateOnly InYear(int year) => Date.AddYears(year - Date.Year);
}
