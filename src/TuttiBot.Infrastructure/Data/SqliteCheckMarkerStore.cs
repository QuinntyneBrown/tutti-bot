using TuttiBot.Application.Changes;
using TuttiBot.Domain.Wake;

namespace TuttiBot.Infrastructure.Data;

public sealed class SqliteCheckMarkerStore(Database database) : ICheckMarkerStore
{
    public string? Find(Guid botId, string check) => database.Query(
        "SELECT marker FROM check_markers WHERE bot_id = $bot AND check_name = $check", row => row.GetString(0),
        ("$bot", botId), ("$check", check)).SingleOrDefault();

    public void Save(
        Guid botId, WakeUp? wakeUp, IReadOnlyDictionary<string, string> markers, IReadOnlyDictionary<Guid, DateTimeOffset>? nextChecks = null) => database.InTransaction(connection =>
    {
        if (wakeUp is not null)
        {
            SqliteWakeStore.Insert(connection, wakeUp);
        }

        SqliteWatchStore.Move(connection, nextChecks ?? new Dictionary<Guid, DateTimeOffset>());
        foreach (var (check, marker) in markers)
        {
            connection.Execute(
                "INSERT INTO check_markers (bot_id, check_name, marker) VALUES ($bot, $check, $marker) "
                + "ON CONFLICT (bot_id, check_name) DO UPDATE SET marker = $marker",
                ("$bot", botId), ("$check", check), ("$marker", marker));
        }
    });
}
