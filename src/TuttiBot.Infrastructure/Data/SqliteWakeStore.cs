using System.Text.Json;
using Microsoft.Data.Sqlite;
using TuttiBot.Application.Bots;
using TuttiBot.Application.Wake;
using TuttiBot.Domain.Actions;
using TuttiBot.Domain.Wake;

namespace TuttiBot.Infrastructure.Data;

public sealed class SqliteWakeStore(Database database, TimeProvider clock) : IWakeStore
{
    private const string Columns =
        "SELECT id, bot_id, origin, state, dedupe_key, created_at, message_id, step_count, more, tainted, held_reason, held_on, changes FROM wake_ups";

    public WakeUp? Find(Guid id) => database.Query(Columns + " WHERE id = $id", Read, ("$id", id)).SingleOrDefault();

    public IReadOnlyList<WakeUp> Open() =>
        database.QueryReadable("wake_ups", Columns + " WHERE state IN ('Pending', 'Handling') ORDER BY rowid", Read);

    public WakeUp? LastFromOwner(Guid botId) => database.QueryReadable(
        "wake_ups",
        Columns + " WHERE bot_id = $bot AND origin = 'Message' ORDER BY rowid DESC LIMIT 1", Read, ("$bot", botId)).SingleOrDefault();

    public WakeUp? OfReply(Guid messageId) => database.QueryReadable(
        "wake_ups",
        Columns + " WHERE id = (SELECT a.wake_up_id FROM messages m JOIN actions a ON a.id = m.action_id WHERE m.id = $message)",
        Read, ("$message", messageId)).SingleOrDefault();

    public IReadOnlyList<WakeUp> Held(HeldReason reason) =>
        database.QueryReadable("wake_ups", Columns + " WHERE state = 'Held' AND held_reason = $reason ORDER BY rowid", Read, ("$reason", reason));

    public void SetState(Guid id, WakeState state, HeldReason? reason = null, DateOnly? heldOn = null) => database.Execute(
        "UPDATE wake_ups SET state = $state, held_reason = $reason, held_on = $on WHERE id = $id",
        ("$id", id), ("$state", state), ("$reason", reason), ("$on", heldOn?.ToString("O")));

    public void MarkTainted(Guid id) => database.Execute("UPDATE wake_ups SET tainted = 1 WHERE id = $id", ("$id", id));

    public void SaveStep(WakeUp wakeUp, int step, Guid requestId, bool more, IReadOnlyList<BotAction> actions) =>
        database.InTransaction(connection =>
        {
            if (connection.Query("SELECT 1 FROM engine_requests WHERE id = $id AND withdrawn = 1", r => 1, ("$id", requestId)).Count > 0)
            {
                return;
            }

            connection.Execute(
                "INSERT INTO wake_steps (wake_up_id, bot_id, number, request_id) VALUES ($wake, $bot, $number, $request)",
                ("$wake", wakeUp.Id), ("$bot", wakeUp.BotId), ("$number", step), ("$request", requestId));
            connection.Execute(
                "UPDATE wake_ups SET step_count = $number, more = $more WHERE id = $wake",
                ("$wake", wakeUp.Id), ("$number", step), ("$more", more));
            foreach (var action in actions)
            {
                SqliteActionStore.Insert(connection, action, clock.GetUtcNow());
            }

            // The body and result can hold memories, so only the IDs and states are kept (L2-022).
            connection.Execute(
                "UPDATE engine_requests SET body = '', result = NULL, handled_at = created.at FROM "
                + "(SELECT strftime('%Y-%m-%dT%H:%M:%fZ','now') AS at) AS created WHERE id = $request",
                ("$request", requestId));
        });

    public bool TryReserveCall(Guid botId, DateOnly day, int limit, DateTimeOffset at) => database.InTransaction(connection =>
    {
        connection.Execute(
            "INSERT INTO call_counts (bot_id, local_date, used) VALUES ($bot, $day, 0) ON CONFLICT DO NOTHING",
            ("$bot", botId), ("$day", day.ToString("O")));
        return connection.Execute(
            "UPDATE call_counts SET used = used + 1, last_at = $at WHERE bot_id = $bot AND local_date = $day AND used < $limit",
            ("$bot", botId), ("$day", day.ToString("O")), ("$limit", limit), ("$at", at)) == 1;
    });

    public bool TryTellLimit(Guid botId, DateOnly day) => database.Execute(
        "UPDATE call_counts SET limit_told = 1 WHERE bot_id = $bot AND local_date = $day AND limit_told = 0",
        ("$bot", botId), ("$day", day.ToString("O"))) == 1;

    public CallsToday Calls(Guid botId, DateOnly day) => database.Query(
        "SELECT used, last_at FROM call_counts WHERE bot_id = $bot AND local_date = $day",
        row => new CallsToday(row.GetInt32(0), row.TextOrNull(1) is { } at ? Database.Time(at) : null),
        ("$bot", botId), ("$day", day.ToString("O"))).SingleOrDefault() ?? new(0, null);

    internal static void Insert(SqliteConnection connection, WakeUp wakeUp) => connection.Execute(
        "INSERT INTO wake_ups (id, bot_id, origin, state, dedupe_key, created_at, message_id, changes) "
        + "VALUES ($id, $bot, $origin, $state, $key, $at, $message, $changes) ON CONFLICT (dedupe_key) DO NOTHING",
        ("$id", wakeUp.Id), ("$bot", wakeUp.BotId), ("$origin", wakeUp.Origin), ("$state", wakeUp.State),
        ("$key", wakeUp.DedupeKey), ("$at", wakeUp.CreatedAt), ("$message", wakeUp.MessageId),
        ("$changes", wakeUp.Changes.Count == 0 ? null : JsonSerializer.Serialize(wakeUp.Changes)));

    private static WakeUp Read(SqliteDataReader r) => new(
        r.Id(0), r.Id(1), Enum.Parse<WakeOrigin>(r.GetString(2)), Enum.Parse<WakeState>(r.GetString(3)), r.GetString(4),
        Database.Time(r.GetString(5)), r.TextOrNull(6) is { } message ? Guid.Parse(message) : null, r.GetInt32(7),
        r.GetBoolean(8), r.GetBoolean(9), r.TextOrNull(10) is { } reason ? Enum.Parse<HeldReason>(reason) : null,
        r.TextOrNull(11) is { } on ? DateOnly.Parse(on, System.Globalization.CultureInfo.InvariantCulture) : null)
    {
        Changes = r.TextOrNull(12) is { } changes ? JsonSerializer.Deserialize<List<DetectedChange>>(changes)! : [],
    };
}
