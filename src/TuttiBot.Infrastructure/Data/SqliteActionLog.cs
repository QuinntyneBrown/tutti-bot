using TuttiBot.Application.Actions;
using TuttiBot.Domain.Actions;

namespace TuttiBot.Infrastructure.Data;

public sealed class SqliteActionLog(Database database, TimeProvider clock) : IActionLog
{
    public void Reject(BotAction action, string why) => database.InTransaction(connection =>
    {
        var proposed = connection.Query(
            "SELECT proposed_at FROM actions WHERE id = $id", row => row.TimeOrNull(0), ("$id", action.Id)).SingleOrDefault();
        if (connection.Execute("DELETE FROM actions WHERE id = $id AND state = 'Proposed'", ("$id", action.Id)) == 1)
        {
            connection.Execute(
                "INSERT INTO action_log (bot_id, at, action_id, kind, content, reason, detail, outcome, proposed_at) "
                + "VALUES ($bot, $at, $id, $kind, $content, $reason, $why, 'Rejected', $proposed)",
                ("$bot", action.BotId), ("$at", clock.GetUtcNow()), ("$id", action.Id), ("$kind", action.Kind),
                ("$content", action.Values), ("$reason", action.Reason), ("$why", why), ("$proposed", proposed));
        }
    });
}
