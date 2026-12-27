using Microsoft.Data.Sqlite;
using TuttiBot.Application.Actions;
using TuttiBot.Domain.Actions;
using TuttiBot.Domain.Chat;

namespace TuttiBot.Infrastructure.Data;

public sealed class SqliteActionStore(Database database) : IActionStore
{
    public IReadOnlyList<BotAction> Proposed(Guid wakeUpId) => database.Query(
        "SELECT id, bot_id, wake_up_id, step, ordinal, kind, \"values\", reason, state, tainted FROM actions "
        + "WHERE wake_up_id = $wake AND state = 'Proposed' ORDER BY step, ordinal",
        r => new BotAction(
            r.Id(0), r.Id(1), r.Id(2), r.GetInt32(3), r.GetInt32(4), r.GetString(5), r.GetString(6), r.GetString(7),
            Enum.Parse<ActionState>(r.GetString(8)), r.GetBoolean(9)),
        ("$wake", wakeUpId));

    public void SetState(Guid actionId, ActionState state) => database.Execute(
        "UPDATE actions SET state = $state WHERE id = $id", ("$id", actionId), ("$state", state));

    public void CompleteWithMessage(Guid actionId, Message message) => database.InTransaction(connection =>
    {
        SqliteChatStore.Insert(connection, message, actionId);
        connection.Execute("UPDATE actions SET state = 'Done' WHERE id = $id", ("$id", actionId));
    });

    internal static void Insert(SqliteConnection connection, BotAction action) => connection.Execute(
        "INSERT INTO actions (id, bot_id, wake_up_id, step, ordinal, kind, \"values\", reason, state, tainted) "
        + "VALUES ($id, $bot, $wake, $step, $ordinal, $kind, $values, $reason, $state, $tainted)",
        ("$id", action.Id), ("$bot", action.BotId), ("$wake", action.WakeUpId), ("$step", action.Step),
        ("$ordinal", action.Ordinal), ("$kind", action.Kind), ("$values", action.Values), ("$reason", action.Reason),
        ("$state", action.State), ("$tainted", action.Tainted));
}
