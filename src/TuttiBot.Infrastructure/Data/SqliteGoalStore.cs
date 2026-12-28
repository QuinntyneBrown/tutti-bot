using System.Globalization;
using Microsoft.Data.Sqlite;
using TuttiBot.Application.Goals;
using TuttiBot.Domain.Goals;

namespace TuttiBot.Infrastructure.Data;

public sealed class SqliteGoalStore(Database database) : IGoalStore
{
    private const string Columns = "SELECT id, bot_id, title, description, status, follow_up_on, untrusted FROM goals";

    /// <summary>Holds when the goal is not active or its bot has room for one more.</summary>
    private const string HasRoom =
        "($status <> 'Active' OR (SELECT COUNT(*) FROM goals WHERE bot_id = $bot AND status = 'Active' AND id <> $id) < $most)";

    public IReadOnlyList<Goal> List(Guid botId) =>
        database.Query(Columns + " WHERE bot_id = $bot ORDER BY position, rowid", Read, ("$bot", botId));

    public bool TryAdd(Goal goal) => database.Execute(
        "INSERT INTO goals (id, bot_id, title, description, status, follow_up_on, untrusted, position) "
        + "SELECT $id, $bot, $title, $description, $status, $on, $untrusted, "
        + "(SELECT COALESCE(MAX(position), 0) + 1 FROM goals WHERE bot_id = $bot) WHERE " + HasRoom,
        [.. Values(goal), ("$untrusted", goal.Untrusted)]) == 1;

    private static (string, object?)[] Values(Goal goal) =>
    [
        ("$id", goal.Id), ("$bot", goal.BotId), ("$title", goal.Title), ("$description", goal.Description),
        ("$status", goal.Status), ("$on", goal.FollowUpOn?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)),
        ("$most", Goal.MostActive),
    ];

    private static Goal Read(SqliteDataReader r) => new(
        r.Id(0), r.Id(1), r.GetString(2), r.GetString(3), Enum.Parse<GoalStatus>(r.GetString(4)),
        r.TextOrNull(5) is { } on ? DateOnly.ParseExact(on, "yyyy-MM-dd", CultureInfo.InvariantCulture) : null, r.GetBoolean(6));
}
