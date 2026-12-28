using TuttiBot.Domain.Records;

namespace TuttiBot.Domain.Tests;

public sealed class LifeEventTests
{
    // Traces to: L2-023
    [Theory]
    [InlineData("1957-01-09", "2027-01-02", "2027-01-01", null)]
    [InlineData("1957-01-09", "2027-01-02", "2027-01-02", "2027-01-02")]
    [InlineData("1957-01-09", "2027-01-02", "2028-01-01", "2027-01-02")]
    [InlineData("1957-01-09", "2027-01-02", "2030-06-01", "2030-01-02")]
    // The reminder can fall in the year before the day itself.
    [InlineData("2020-01-03", "2026-12-27", "2027-12-26", "2026-12-27")]
    [InlineData("2020-01-03", "2026-12-27", "2027-12-27", "2027-12-27")]
    // 29 February is reminded each year, a week before its day in that year.
    [InlineData("2024-02-29", "2027-02-21", "2027-02-21", "2027-02-21")]
    [InlineData("2024-02-29", "2027-02-21", "2028-02-22", "2028-02-22")]
    [InlineData("2024-02-29", "2027-02-21", "2029-02-21", "2029-02-21")]
    public void A_yearly_follow_up_falls_due_as_long_before_each_time(string date, string followUp, string today, string? due) =>
        Assert.Equal(due is null ? null : DateOnly.Parse(due), Event(date, true, followUp).DueBy(DateOnly.Parse(today)));

    // Traces to: L2-009
    [Theory]
    [InlineData("2027-01-09", false, "2027-01-09", "2027-01-09")]
    [InlineData("2027-01-09", false, "2027-01-10", null)]
    [InlineData("1957-01-09", true, "2027-01-10", "2028-01-09")]
    [InlineData("2024-02-29", true, "2027-02-28", "2027-02-28")]
    [InlineData("2030-01-09", true, "2027-01-01", "2030-01-09")]
    public void The_next_time_is_the_day_itself_or_its_day_in_a_later_year(string date, bool yearly, string from, string? next) =>
        Assert.Equal(next is null ? null : DateOnly.Parse(next), Event(date, yearly, null).NextFrom(DateOnly.Parse(from)));

    private static LifeEvent Event(string date, bool yearly, string? followUp) => new(
        Guid.NewGuid(), DateOnly.Parse(date), "A synthetic birthday", "", yearly, [], followUp is null ? null : new(DateOnly.Parse(followUp), [Guid.NewGuid()]), null,
        "This app", DateTimeOffset.UnixEpoch);
}
