using Microsoft.Data.Sqlite;
using TuttiBot.Application.Bots;
using TuttiBot.Domain;
using TuttiBot.Domain.Bots;

namespace TuttiBot.Infrastructure.Data;

public sealed class SqliteBotStore(Database database) : IBotStore
{
    private const string Columns =
        "SELECT id, name, purpose, agents_file, status, steps_per_wake_up, daily_calls, heartbeat_minutes, running_stall_minutes, queued_stall_minutes FROM bots";

    public IReadOnlyList<Bot> List() => database.Query(Columns + " ORDER BY name_key", Read);

    public Bot? Find(Guid id) => database.Query(Columns + " WHERE id = $id", Read, ("$id", id)).SingleOrDefault();

    public Bot? First() => database.Query(Columns + " ORDER BY rowid LIMIT 1", Read).SingleOrDefault();

    public void Add(Bot bot) => Save(
        "INSERT INTO bots (id, name, name_key, purpose, agents_file, status, steps_per_wake_up, daily_calls, heartbeat_minutes) "
        + "VALUES ($id, $name, $key, $purpose, $agents, $status, $steps, $calls, $heartbeat)",
        bot,
        ("$status", bot.Status), ("$steps", bot.Limits.StepsPerWakeUp), ("$calls", bot.Limits.DailyCalls),
        ("$heartbeat", bot.Limits.HeartbeatMinutes));

    public void Update(Bot bot) => Save(
        "UPDATE bots SET name = $name, name_key = $key, purpose = $purpose, agents_file = $agents, status = $status WHERE id = $id",
        bot, ("$status", bot.Status));

    public void SaveLimits(Guid id, BotLimits limits) => database.Execute(
        "UPDATE bots SET steps_per_wake_up = $steps, daily_calls = $calls, heartbeat_minutes = $heartbeat, running_stall_minutes = $running, "
        + "queued_stall_minutes = $queued WHERE id = $id",
        ("$id", id), ("$steps", limits.StepsPerWakeUp), ("$calls", limits.DailyCalls), ("$heartbeat", limits.HeartbeatMinutes),
        ("$running", limits.RunningStallMinutes), ("$queued", limits.QueuedStallMinutes));

    private void Save(string sql, Bot bot, params (string, object?)[] more)
    {
        try
        {
            database.Execute(sql,
            [
                ("$id", bot.Id), ("$name", bot.Name), ("$key", bot.Name.ToUpperInvariant()), ("$purpose", bot.Purpose),
                ("$agents", bot.AgentsFile), .. more,
            ]);
        }
        catch (SqliteException refused) when (refused.SqliteExtendedErrorCode == 2067)
        {
            throw new DomainException("name", "A bot already has that name. Choose another name.");
        }
    }

    private static Bot Read(SqliteDataReader r) => new(
        r.Id(0), r.GetString(1), r.GetString(2), r.GetString(3), Enum.Parse<BotStatus>(r.GetString(4)),
        new BotLimits(r.GetInt32(5), r.GetInt32(6), r.GetInt32(7), r.GetInt32(8), r.GetInt32(9)));
}
