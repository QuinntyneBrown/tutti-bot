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

    public Goal? Find(Guid botId, Guid goalId) =>
        database.Query(Columns + " WHERE bot_id = $bot AND id = $id", Read, ("$bot", botId), ("$id", goalId)).SingleOrDefault();

    public bool TryChange(Goal goal, Guid actionId, DateTimeOffset at) => database.InTransaction(connection =>
        connection.Execute(
            "UPDATE goals SET title = $title, description = $description, status = $status, follow_up_on = $on, untrusted = $untrusted "
            + "WHERE id = $id AND bot_id = $bot AND EXISTS (SELECT 1 FROM actions WHERE id = $action AND state = 'Running') AND " + HasRoom,
            [.. Values(goal), ("$untrusted", goal.Untrusted), ("$action", actionId)]) == 1
        && connection.Execute(
            "UPDATE actions SET state = 'Done', ended_at = $at WHERE id = $action", ("$action", actionId), ("$at", at)) == 1);

    public bool TryAdd(Goal goal) => database.Execute(
        "INSERT INTO goals (id, bot_id, title, description, status, follow_up_on, untrusted, position) "
        + "SELECT $id, $bot, $title, $description, $status, $on, $untrusted, "
        + "(SELECT COALESCE(MAX(position), 0) + 1 FROM goals WHERE bot_id = $bot) WHERE " + HasRoom,
        [.. Values(goal), ("$untrusted", goal.Untrusted)]) == 1;

    public bool TryUpdate(Goal goal, int? place) => database.InTransaction(connection =>
    {
        var saved = connection.Execute(
            "UPDATE goals SET title = $title, description = $description, status = $status, follow_up_on = $on "
            + "WHERE id = $id AND bot_id = $bot AND " + HasRoom,
            Values(goal)) == 1;
        if (saved && place is { } to)
        {
            var order = connection.Query(
                "SELECT id FROM goals WHERE bot_id = $bot AND id <> $id ORDER BY position, rowid",
                r => r.Id(0), ("$bot", goal.BotId), ("$id", goal.Id));
            order.Insert(Math.Clamp(to - 1, 0, order.Count), goal.Id);
            for (var at = 0; at < order.Count; at++)
            {
                connection.Execute("UPDATE goals SET position = $at WHERE id = $id", ("$at", at + 1), ("$id", order[at]));
            }
        }

        return saved;
    });

    public bool Confirm(Guid botId, Guid goalId) => database.InTransaction(connection =>
    {
        (string, object?)[] named = [("$id", goalId), ("$bot", botId)];
        connection.Execute("UPDATE goal_notes SET untrusted = 0 WHERE goal_id = $id AND bot_id = $bot", named);
        return connection.Execute("UPDATE goals SET untrusted = 0 WHERE id = $id AND bot_id = $bot", named) == 1;
    });

    public bool Delete(Guid botId, Guid goalId) =>
        database.Execute("DELETE FROM goals WHERE id = $id AND bot_id = $bot", ("$id", goalId), ("$bot", botId)) == 1;

    public IReadOnlyList<GoalNote> Notes(Guid botId, int perGoal) => database.Query(
        "SELECT id, goal_id, at, text, untrusted FROM ("
        + "SELECT *, rowid AS made, ROW_NUMBER() OVER (PARTITION BY goal_id ORDER BY rowid DESC) AS age FROM goal_notes WHERE bot_id = $bot"
        + ") WHERE age <= $most ORDER BY made",
        r => new GoalNote(r.Id(0), r.Id(1), Database.Time(r.GetString(2)), r.GetString(3), r.GetBoolean(4)),
        ("$bot", botId), ("$most", perGoal));

    public bool TryAddNote(Guid botId, GoalNote note) => database.InTransaction(connection =>
    {
        connection.Execute(
            "INSERT INTO goal_notes (id, bot_id, goal_id, at, text, untrusted) SELECT $id, $bot, $goal, $at, $text, $untrusted "
            + "WHERE EXISTS (SELECT 1 FROM goals WHERE id = $goal AND bot_id = $bot) ON CONFLICT DO NOTHING",
            ("$id", note.Id), ("$bot", botId), ("$goal", note.GoalId), ("$at", note.At), ("$text", note.Text), ("$untrusted", note.Untrusted));
        return connection.Execute(
            "UPDATE actions SET state = 'Done', ended_at = $at WHERE id = $id AND state = 'Running' "
            + "AND EXISTS (SELECT 1 FROM goal_notes WHERE id = $id)", ("$id", note.Id), ("$at", note.At)) == 1;
    });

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
