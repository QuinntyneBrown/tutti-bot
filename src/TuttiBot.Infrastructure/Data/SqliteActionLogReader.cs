using Microsoft.Data.Sqlite;
using TuttiBot.Application.Actions;

namespace TuttiBot.Infrastructure.Data;

public sealed class SqliteActionLogReader(Database database) : IActionLogReader
{
    private const string Columns =
        "SELECT l.id, l.bot_id, b.name, l.kind, l.content, l.reason, l.policy_result, l.decision, l.channel, l.decided_at, l.outcome, "
        + "l.detail, l.proposed_at, l.at FROM action_log l LEFT JOIN bots b ON b.id = l.bot_id";

    private const string Matching =
        " WHERE ($bot IS NULL OR l.bot_id = $bot) AND ($kind IS NULL OR l.kind = $kind) AND ($outcome IS NULL OR l.outcome = $outcome)";

    public ActionLogPage Page(ActionLogFilter filter, int page) => database.InTransaction(connection =>
    {
        (string, object?)[] match = [("$bot", filter.BotId), ("$kind", filter.Kind), ("$outcome", filter.Outcome)];
        var total = connection.Query("SELECT COUNT(*) FROM action_log l" + Matching, row => row.GetInt32(0), match)[0];
        var shown = Math.Clamp(page, 1, Math.Max(1, (total + ActionLogPage.Size - 1) / ActionLogPage.Size));
        return new ActionLogPage(
            connection.Query(
                Columns + Matching + " ORDER BY l.at DESC, l.id DESC LIMIT $size OFFSET $skip", Read,
                [.. match, ("$size", ActionLogPage.Size), ("$skip", (shown - 1) * ActionLogPage.Size)]),
            shown, total);
    });

    public ActionLogEntry? Find(long id) => database.Query(Columns + " WHERE l.id = $id", Read, ("$id", id)).SingleOrDefault();

    private static ActionLogEntry Read(SqliteDataReader row) => new(
        row.GetInt64(0), row.Id(1), row.TextOrNull(2), row.GetString(3), row.TextOrNull(4), row.TextOrNull(5), row.TextOrNull(6),
        row.TextOrNull(7), row.TextOrNull(8), row.TimeOrNull(9), row.GetString(10), row.TextOrNull(11), row.TimeOrNull(12),
        Database.Time(row.GetString(13)));
}
