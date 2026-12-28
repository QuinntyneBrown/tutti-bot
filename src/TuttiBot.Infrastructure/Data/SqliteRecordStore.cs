using System.Globalization;
using Microsoft.Data.Sqlite;
using TuttiBot.Application.Records;
using TuttiBot.Domain.Records;

namespace TuttiBot.Infrastructure.Data;

public sealed class SqliteRecordStore(Database database) : IRecordStore
{
    private const string Owner = "owner";

    /// <summary>What every record has, in the order that <see cref="Read{T}"/> reads it, after its own columns.</summary>
    private const string Common =
        "follow_up_on, written_by, source, written_at, untrusted, "
        + "(SELECT group_concat(bot_id) FROM follow_up_bots WHERE record_id = r.id), COUNT(*) OVER ()";

    private const string Contacts = "SELECT id, name, notes, " + Common + " FROM contacts r ";

    public Contact? FindContact(Guid id) => database.Query(Contacts + "WHERE id = $id", Contact, ("$id", id)).SingleOrDefault()?.Record;

    public Found<Contact> SearchContacts(string text) => Search(
        "contacts", Contacts + "WHERE name LIKE $like ESCAPE '\\' OR notes LIKE $like ESCAPE '\\' ORDER BY name COLLATE NOCASE, id",
        Contact, ("$like", Like(text)));

    public bool TrySave(SharedRecord record, Guid? actionId, DateTimeOffset at) => database.InTransaction(connection =>
    {
        if (actionId is not null && connection.Execute(
            "UPDATE actions SET state = 'Done', ended_at = $at WHERE id = $id AND state = 'Running'", ("$id", actionId), ("$at", at)) == 0)
        {
            return false;
        }

        switch (record)
        {
            case Contact contact:
                Save(connection, "contacts", contact, ("name", contact.Name), ("notes", contact.Notes));
                break;
            default:
                throw new InvalidOperationException($"No table for {record.GetType().Name}");
        }

        connection.Execute("DELETE FROM follow_up_bots WHERE record_id = $id", ("$id", record.Id));
        foreach (var bot in record.FollowUp?.BotIds ?? [])
        {
            connection.Execute("INSERT INTO follow_up_bots (record_id, bot_id) VALUES ($id, $bot)", ("$id", record.Id), ("$bot", bot));
        }

        return true;
    });

    /// <summary>The text as a value for LIKE in which nothing is a wildcard.</summary>
    private static string Like(string text) =>
        $"%{text.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_")}%";

    /// <param name="table">The host's own words, as are the names of <paramref name="own"/>.</param>
    private static void Save(SqliteConnection connection, string table, SharedRecord record, params (string Name, object? Value)[] own)
    {
        (string Name, object? Value)[] all =
        [
            .. own, ("follow_up_on", record.FollowUp?.On), ("written_by", record.WrittenBy?.ToString() ?? Owner), ("source", record.Source),
            ("written_at", record.WrittenAt), ("untrusted", record.Untrusted),
        ];
        connection.Execute(
            $"INSERT INTO {table} (id, {string.Join(", ", all.Select(column => column.Name))}) "
            + $"VALUES ($id, {string.Join(", ", all.Select(column => $"${column.Name}"))}) "
            + $"ON CONFLICT (id) DO UPDATE SET {string.Join(", ", all.Select(column => $"{column.Name} = excluded.{column.Name}"))}",
            [("$id", record.Id), .. all.Select(column => ($"${column.Name}", column.Value))]);
    }

    private static Row<Contact> Contact(SqliteDataReader r) => Read(r, 3, (followUp, writer, source, at, untrusted) =>
        new Contact(r.Id(0), r.GetString(1), r.GetString(2), followUp, writer, source, at, untrusted));

    /// <param name="at">Where the common columns begin.</param>
    private static Row<T> Read<T>(SqliteDataReader r, int at, Func<FollowUp?, Guid?, string, DateTimeOffset, bool, T> make) => new(
        make(
            r.TextOrNull(at) is { } on
                ? new(DateOnly.ParseExact(on, "yyyy-MM-dd", CultureInfo.InvariantCulture), [.. (r.TextOrNull(at + 5) ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries).Select(Guid.Parse)])
                : null,
            r.GetString(at + 1) is var writer && writer == Owner ? null : Guid.Parse(writer),
            r.GetString(at + 2), Database.Time(r.GetString(at + 3)), r.GetBoolean(at + 4)),
        r.GetInt32(at + 6));

    private Found<T> Search<T>(string table, string sql, Func<SqliteDataReader, Row<T>> map, params (string, object?)[] parameters)
        where T : SharedRecord
    {
        var rows = database.QueryReadable(table, sql + " LIMIT $most", map, [.. parameters, ("$most", Found<T>.Most)]);
        return new([.. rows.Select(row => row.Record)], rows.Count == 0 ? 0 : rows[0].Matches - rows.Count);
    }

    private sealed record Row<T>(T Record, int Matches);
}
