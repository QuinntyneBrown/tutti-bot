using TuttiBot.Application.Actions;
using TuttiBot.Domain.Actions;
using TuttiBot.Domain.Chat;

namespace TuttiBot.Infrastructure.Data;

public sealed class SqliteOutsideAttemptStore(Database database, TimeProvider clock) : IOutsideAttemptStore
{
    public bool TryBegin(BotAction action) => database.Execute(
        "INSERT INTO outside_attempts (action_id, bot_id, started_at) "
        + "SELECT id, bot_id, $now FROM actions WHERE id = $id AND state = 'Running' ON CONFLICT (action_id) DO NOTHING",
        ("$id", action.Id), ("$now", clock.GetUtcNow())) == 1;

    public IReadOnlyList<BotAction> Open() => database.QueryReadable(
        "actions",
        SqliteActionStore.Columns + " WHERE state = 'Running' AND id IN (SELECT action_id FROM outside_attempts WHERE finished_at IS NULL) ORDER BY rowid",
        SqliteActionStore.Read);

    public IReadOnlyList<BotAction> Unclear() => database.QueryReadable(
        "actions",
        SqliteActionStore.Columns + " WHERE state = 'Failed' AND id IN (SELECT action_id FROM outside_attempts WHERE outcome = 'Unclear') "
        + "AND id NOT IN (SELECT retry_of FROM actions WHERE retry_of IS NOT NULL) ORDER BY ended_at DESC",
        SqliteActionStore.Read);

    public void Forget(Guid actionId) => database.Execute(
        "DELETE FROM outside_attempts WHERE action_id = $id AND finished_at IS NULL", ("$id", actionId));

    public bool End(Guid actionId, OutsideOutcome outcome, Message? say) => database.InTransaction(connection =>
    {
        if (connection.Execute(
                "UPDATE outside_attempts SET finished_at = $now, outcome = $outcome WHERE action_id = $id AND finished_at IS NULL",
                ("$id", actionId), ("$outcome", outcome), ("$now", clock.GetUtcNow())) == 0)
        {
            return false;
        }

        connection.Execute(
            "UPDATE actions SET state = $state, ended_at = $now WHERE id = $id AND state = 'Running'",
            ("$id", actionId), ("$state", outcome == OutsideOutcome.Done ? ActionState.Done : ActionState.Failed), ("$now", clock.GetUtcNow()));
        if (say is not null)
        {
            SqliteChatStore.Insert(connection, say, null);
        }

        return true;
    });
}
