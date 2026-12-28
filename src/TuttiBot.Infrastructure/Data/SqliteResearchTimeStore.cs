using System.Globalization;
using TuttiBot.Application.Research;
using TuttiBot.Domain.Bots;

namespace TuttiBot.Infrastructure.Data;

public sealed class SqliteResearchTimeStore(Database database) : IResearchTimeStore
{
    private const string Format = "HH:mm";

    public IReadOnlyList<ResearchTime> List(Guid botId) => database.Query(
        "SELECT local_time, added_at FROM research_times WHERE bot_id = $bot ORDER BY local_time",
        r => new ResearchTime(TimeOnly.ParseExact(r.GetString(0), Format, CultureInfo.InvariantCulture), Database.Time(r.GetString(1))),
        ("$bot", botId));

    public void Replace(Guid botId, IReadOnlyCollection<ResearchTime> times) => database.InTransaction(connection =>
    {
        foreach (var gone in List(botId).ExceptBy(times.Select(time => time.At), time => time.At))
        {
            connection.Execute(
                "DELETE FROM research_times WHERE bot_id = $bot AND local_time = $time", ("$bot", botId), ("$time", Text(gone)));
        }

        foreach (var time in times)
        {
            connection.Execute(
                "INSERT INTO research_times (bot_id, local_time, added_at) VALUES ($bot, $time, $at) ON CONFLICT DO NOTHING",
                ("$bot", botId), ("$time", Text(time)), ("$at", time.AddedAt));
        }
    });

    private static string Text(ResearchTime time) => time.At.ToString(Format, CultureInfo.InvariantCulture);
}
