using TuttiBot.Application.Actions;
using TuttiBot.Domain.Actions;

namespace TuttiBot.Infrastructure.Data;

public sealed class SqliteActionLog(Database database, TimeProvider clock) : IActionLog
{
    // For a rejection, the policy result says why.
    public void Reject(BotAction action, string why) => database.InTransaction(connection =>
    {
        if (connection.Execute("DELETE FROM actions WHERE id = $id AND state = 'Proposed'", ("$id", action.Id)) == 1)
        {
            connection.Execute(
                "INSERT INTO action_log (bot_id, at, action_id, kind, content, reason, policy_result, outcome) "
                + "VALUES ($bot, $at, $id, $kind, $content, $reason, $why, 'Rejected')",
                ("$bot", action.BotId), ("$at", clock.GetUtcNow()), ("$id", action.Id), ("$kind", action.Kind),
                ("$content", action.Values), ("$reason", action.Reason), ("$why", why));
        }
    });
}
