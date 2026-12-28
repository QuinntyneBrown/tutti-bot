using TuttiBot.Application.Chat;
using TuttiBot.Domain.Actions;
using TuttiBot.Domain.Engine;

namespace TuttiBot.Infrastructure.Data;

public sealed class SqliteProgressStore(Database database) : IProgressStore
{
    public IReadOnlyList<BotAction> Actions(Guid botId, DateTimeOffset since, int limit) => database.Query(
        SqliteActionStore.Columns + " WHERE bot_id = $bot AND kind <> 'message.owner' "
        + "AND (state IN ('Waiting', 'Running') OR (state IN ('Done', 'Failed') AND ended_at >= $since)) "
        + "ORDER BY state IN ('Done', 'Failed'), rowid DESC LIMIT $limit",
        SqliteActionStore.Read, ("$bot", botId), ("$since", since), ("$limit", limit));

    public IReadOnlyList<EngineRequest> Jobs(Guid botId, DateTimeOffset since, int limit) => database.Query(
        SqliteEngineRequestStore.Columns + " AS job WHERE bot_id = $bot AND action_id IS NULL "
        + "AND (state IN ('Saved', 'Sending', 'Unknown', 'Accepted') OR (state IN ('Failed', 'Cancelled', 'Refused') "
        + "AND handled_at >= $since AND NOT EXISTS (SELECT 1 FROM engine_requests WHERE retry_of = job.id))) "
        + "ORDER BY handled_at IS NOT NULL, rowid DESC LIMIT $limit",
        SqliteEngineRequestStore.Read, ("$bot", botId), ("$since", since), ("$limit", limit));
}
