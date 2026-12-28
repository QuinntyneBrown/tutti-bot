using System.Globalization;
using Microsoft.Data.Sqlite;
using TuttiBot.Application.Watch;
using TuttiBot.Domain.Watch;

namespace TuttiBot.Infrastructure.Data;

public sealed class SqliteWatchStore(Database database) : IWatchStore
{
    private const string Columns =
        "SELECT id, bot_id, description, url, interval, next_check_at, target_amount, target_currency, untrusted FROM watch_items";

    public IReadOnlyList<WatchItem> List(Guid botId) =>
        database.QueryReadable("watch_items", Columns + " WHERE bot_id = $bot ORDER BY rowid", Read, ("$bot", botId));

    public WatchItem? Find(Guid botId, Guid itemId) =>
        database.Query(Columns + " WHERE bot_id = $bot AND id = $id", Read, ("$bot", botId), ("$id", itemId)).SingleOrDefault();

    public bool TryAdd(WatchItem item, Guid? actionId, DateTimeOffset at) => Save(
        "INSERT INTO watch_items (id, bot_id, description, url, interval, next_check_at, target_amount, target_currency, untrusted) "
        + "SELECT $id, $bot, $description, $url, $interval, $next, $amount, $currency, $untrusted "
        + "WHERE (SELECT COUNT(*) FROM watch_items WHERE bot_id = $bot) < $most",
        item, actionId, at);

    public bool TryUpdate(WatchItem item, Guid? actionId, DateTimeOffset at) => Save(
        "UPDATE watch_items SET description = $description, url = $url, interval = $interval, next_check_at = $next, "
        + "target_amount = $amount, target_currency = $currency, untrusted = $untrusted WHERE id = $id AND bot_id = $bot",
        item, actionId, at);

    public IReadOnlyList<PriceReading> Readings(Guid botId, int perItem) => database.QueryReadable(
        "price_readings",
        "SELECT id, watch_item_id, amount, currency, read_at, source FROM ("
        + "SELECT *, rowid AS made, ROW_NUMBER() OVER (PARTITION BY watch_item_id ORDER BY rowid DESC) AS age "
        + "FROM price_readings WHERE bot_id = $bot) WHERE age <= $most ORDER BY made DESC",
        r => new PriceReading(
            r.Id(0), r.Id(1), new(Amount(r.GetString(2)), r.GetString(3)), Database.Time(r.GetString(4)), r.GetString(5)),
        ("$bot", botId), ("$most", perItem));

    public bool Confirm(Guid botId, Guid itemId) => database.Execute(
        "UPDATE watch_items SET untrusted = 0 WHERE id = $id AND bot_id = $bot", ("$id", itemId), ("$bot", botId)) == 1;

    public bool Delete(Guid botId, Guid itemId) =>
        database.Execute("DELETE FROM watch_items WHERE id = $id AND bot_id = $bot", ("$id", itemId), ("$bot", botId)) == 1;

    /// <summary>Moves items to their next check, in the transaction of the wake-up that reports them.</summary>
    internal static void Move(SqliteConnection connection, IReadOnlyDictionary<Guid, DateTimeOffset> nextChecks)
    {
        foreach (var (item, next) in nextChecks)
        {
            connection.Execute("UPDATE watch_items SET next_check_at = $next WHERE id = $id", ("$id", item), ("$next", next));
        }
    }

    /// <summary>Adds a reading if the item is still the bot's.</summary>
    internal static void Insert(SqliteConnection connection, Guid botId, PriceReading reading) => connection.Execute(
        "INSERT INTO price_readings (id, bot_id, watch_item_id, amount, currency, read_at, source) "
        + "SELECT $id, $bot, $item, $amount, $currency, $at, $source WHERE EXISTS (SELECT 1 FROM watch_items WHERE id = $item AND bot_id = $bot)",
        ("$id", reading.Id), ("$bot", botId), ("$item", reading.WatchItemId), ("$amount", Text(reading.Price.Amount)),
        ("$currency", reading.Price.Currency), ("$at", reading.ReadAt), ("$source", reading.Source));

    /// <param name="sql">Ends in a condition, to which that the action still runs is added.</param>
    private bool Save(string sql, WatchItem item, Guid? actionId, DateTimeOffset at) => database.InTransaction(connection =>
        connection.Execute(
            sql + " AND ($action IS NULL OR EXISTS (SELECT 1 FROM actions WHERE id = $action AND state = 'Running'))",
            [.. Values(item), ("$action", actionId)]) == 1
        && (actionId is null || connection.Execute(
            "UPDATE actions SET state = 'Done', ended_at = $at WHERE id = $action", ("$action", actionId), ("$at", at)) == 1));

    private static (string, object?)[] Values(WatchItem item) =>
    [
        ("$id", item.Id), ("$bot", item.BotId), ("$description", item.Description), ("$url", item.Url),
        ("$interval", item.Interval.ToString().ToLowerInvariant()), ("$next", item.NextCheckAt),
        ("$amount", item.Target is { } target ? Text(target.Amount) : null), ("$currency", item.Target?.Currency),
        ("$untrusted", item.Untrusted), ("$most", WatchItem.MostPerBot),
    ];

    private static WatchItem Read(SqliteDataReader r) => new(
        r.Id(0), r.Id(1), r.GetString(2), r.TextOrNull(3), Enum.Parse<WatchInterval>(r.GetString(4), ignoreCase: true),
        Database.Time(r.GetString(5)), r.TextOrNull(6) is { } amount ? new(Amount(amount), r.GetString(7)) : null, r.GetBoolean(8));

    private static string Text(decimal amount) => amount.ToString(CultureInfo.InvariantCulture);

    private static decimal Amount(string text) => decimal.Parse(text, CultureInfo.InvariantCulture);
}
