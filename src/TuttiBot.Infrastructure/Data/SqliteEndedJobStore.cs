using TuttiBot.Application.Changes;

namespace TuttiBot.Infrastructure.Data;

public sealed class SqliteEndedJobStore(Database database) : IEndedJobStore
{
    public IReadOnlyList<HandledJob> After(Guid botId, long number, int limit) => database.InTransaction(connection =>
        connection.Query(
            "SELECT id, action_id, handled_number FROM engine_requests WHERE bot_id = $bot AND action_id IS NOT NULL "
            + "AND handled_number > $number ORDER BY handled_number LIMIT $limit",
            r => (Id: r.Id(0), Action: r.Id(1), Number: r.GetInt64(2)),
            ("$bot", botId), ("$number", number), ("$limit", limit))
        .ConvertAll(ended => new HandledJob(
            ended.Number,
            connection.Query(SqliteEngineRequestStore.Columns + " WHERE id = $id", SqliteEngineRequestStore.Read, ("$id", ended.Id)).Single(),
            connection.Query(SqliteActionStore.Columns + " WHERE id = $id", SqliteActionStore.Read, ("$id", ended.Action)).Single())));
}
