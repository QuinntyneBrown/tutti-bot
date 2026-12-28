using Microsoft.Data.Sqlite;
using TuttiBot.Application.Actions;
using TuttiBot.Application.Chat;
using TuttiBot.Domain.Actions;
using TuttiBot.Domain.Chat;

namespace TuttiBot.Infrastructure.Data;

public sealed class SqliteActionStore(Database database, TimeProvider clock) : IActionStore
{
    internal const string Columns =
        "SELECT id, bot_id, wake_up_id, step, ordinal, kind, \"values\", reason, state, tainted, ended_at FROM actions";

    public BotAction? Find(Guid actionId) => database.Query(Columns + " WHERE id = $id", Read, ("$id", actionId)).SingleOrDefault();

    public IReadOnlyList<BotAction> Unfinished(Guid wakeUpId) => database.Query(
        Columns + " WHERE wake_up_id = $wake AND state IN ('Proposed', 'Running') ORDER BY step, ordinal", Read,
        ("$wake", wakeUpId));

    public IReadOnlyList<BotAction> Done(Guid wakeUpId, string kind) => database.Query(
        Columns + " WHERE wake_up_id = $wake AND state = 'Done' AND kind = $kind ORDER BY step, ordinal", Read,
        ("$wake", wakeUpId), ("$kind", kind));

    public IReadOnlyList<BotAction> Running() => database.QueryReadable("actions", Columns + " WHERE state = 'Running' ORDER BY rowid", Read);

    // Compare and set.
    public bool TryTransition(Guid actionId, ActionState from, ActionState to) => BotAction.Allows(from, to) && database.Execute(
        "UPDATE actions SET state = $to, ended_at = $ended, policy_result = coalesce(policy_result, 'Run') WHERE id = $id AND state = $from", ("$id", actionId), ("$from", from), ("$to", to),
        ("$ended", to is ActionState.Done or ActionState.Failed ? clock.GetUtcNow() : null)) == 1;

    public void CompleteWithMessage(Guid actionId, Message message, ReplyTiming? timing = null) => database.InTransaction(connection =>
    {
        if (connection.Execute(
                "UPDATE actions SET state = 'Done', ended_at = $now WHERE id = $id AND state = 'Running'",
                ("$id", actionId), ("$now", clock.GetUtcNow())) == 1)
        {
            SqliteChatStore.Insert(connection, message, actionId);
            if (timing is not null)
            {
                SqliteReplyTimingStore.Insert(connection, timing);
            }
        }
    });

    internal static BotAction Read(SqliteDataReader r) => new(
        r.Id(0), r.Id(1), r.Id(2), r.GetInt32(3), r.GetInt32(4), r.GetString(5), r.GetString(6), r.GetString(7),
        Enum.Parse<ActionState>(r.GetString(8)), r.GetBoolean(9))
    {
        EndedAt = r.TextOrNull(10) is { } ended ? Database.Time(ended) : null,
    };

    internal static void Insert(SqliteConnection connection, BotAction action, DateTimeOffset proposedAt) => connection.Execute(
        "INSERT INTO actions (id, bot_id, wake_up_id, step, ordinal, kind, \"values\", reason, state, tainted, proposed_at) "
        + "VALUES ($id, $bot, $wake, $step, $ordinal, $kind, $values, $reason, $state, $tainted, $proposed)",
        ("$id", action.Id), ("$bot", action.BotId), ("$wake", action.WakeUpId), ("$step", action.Step),
        ("$ordinal", action.Ordinal), ("$kind", action.Kind), ("$values", action.Values), ("$reason", action.Reason),
        ("$state", action.State), ("$tainted", action.Tainted), ("$proposed", proposedAt));
}
