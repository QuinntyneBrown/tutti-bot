using Microsoft.Data.Sqlite;
using TuttiBot.Application.Research;

namespace TuttiBot.Infrastructure.Data;

public sealed class SqliteResearchStore(Database database) : IResearchStore
{
    private const string Columns = "SELECT id, bot_id, request, summary, findings, at FROM research_results";

    public IReadOnlyList<WatchFields> Watched(Guid botId, IReadOnlyCollection<Guid> ids) => database.Query(
        "SELECT id, description, url, target_amount || ' ' || target_currency FROM watch_items "
        + "WHERE bot_id = $bot AND id IN (SELECT value FROM json_each($ids)) ORDER BY rowid",
        r => new WatchFields(r.Id(0), r.GetString(1), r.TextOrNull(2), r.TextOrNull(3)),
        ("$bot", botId), ("$ids", System.Text.Json.JsonSerializer.Serialize(ids)));

    public void Save(ResearchResult result, Guid? actionId) => database.InTransaction(connection =>
    {
        var added = connection.Execute(
            "INSERT INTO research_results (id, bot_id, request, summary, findings, at) "
            + "VALUES ($id, $bot, $request, $summary, $findings, $at) ON CONFLICT DO NOTHING",
            ("$id", result.Id), ("$bot", result.BotId), ("$request", result.Request), ("$summary", result.Summary),
            ("$findings", result.Findings), ("$at", result.At)) == 1;
        foreach (var price in added ? result.Prices : [])
        {
            SqliteWatchStore.Insert(connection, result.BotId, price);
        }

        connection.Execute(
            "UPDATE actions SET state = 'Done', ended_at = $at WHERE id = $id AND state = 'Running'", ("$id", actionId), ("$at", result.At));
    });

    public ResearchResult? Find(Guid id) => database.Query(Columns + " WHERE id = $id", Read, ("$id", id)).SingleOrDefault();

    public IReadOnlyList<ResearchResult> Latest(Guid botId, int limit) => database.Query(
        Columns + " WHERE bot_id = $bot ORDER BY rowid DESC LIMIT $limit",
        Read, ("$bot", botId), ("$limit", limit));

    private static ResearchResult Read(SqliteDataReader r) =>
        new(r.Id(0), r.Id(1), r.GetString(2), r.GetString(3), r.GetString(4), Database.Time(r.GetString(5)));
}
