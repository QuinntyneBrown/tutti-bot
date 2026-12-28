using TuttiBot.Domain.Bots;

namespace TuttiBot.Application.Research;

/// <summary>Finds which research time is due, by the clock on the wall (ADR 0011).</summary>
public static class ResearchSchedule
{
    /// <summary>
    /// The newest local time that has come since it was set and after <paramref name="last"/>, the local time that ran
    /// last. Older ones that were missed are covered by it. Null when none has.
    /// </summary>
    public static DateTime? Due(IEnumerable<ResearchTime> times, DateTime? last, DateTimeOffset now, TimeZoneInfo zone)
    {
        var today = DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(now, zone).DateTime);
        return times
            .SelectMany(time => new[] { today.AddDays(-1), today }, (time, day) => (time.AddedAt, Local: day.ToDateTime(time.At)))
            .Where(due => (last is null || due.Local > last) && Instant(due.Local, zone) is var at && at > due.AddedAt && at <= now)
            .Select(due => (DateTime?)due.Local)
            .Max();
    }

    /// <summary>A time that a clock change skips comes at the next minute there is; one that it repeats, the first time.</summary>
    private static DateTimeOffset Instant(DateTime local, TimeZoneInfo zone)
    {
        while (zone.IsInvalidTime(local))
        {
            local = local.AddMinutes(1);
        }

        return new(local, zone.IsAmbiguousTime(local) ? zone.GetAmbiguousTimeOffsets(local).Max() : zone.GetUtcOffset(local));
    }
}
