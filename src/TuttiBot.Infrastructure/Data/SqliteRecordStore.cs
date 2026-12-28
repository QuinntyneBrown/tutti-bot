using System.Globalization;
using System.Text.Json;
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

    private const string Entities = "SELECT id, name, kind, " + Common + " FROM entities r ";

    private const string Events =
        "SELECT id, date, title, notes, yearly, (SELECT group_concat(contact_id) FROM life_event_contacts WHERE life_event_id = r.id), "
        + Common + " FROM life_events r ";

    public Found<SharedRecord> Browse(RecordType type, string text, int offset)
    {
        return type switch
        {
            RecordType.Contact => Page("contacts", Contacts, "name", "notes", "name COLLATE NOCASE", Contact),
            RecordType.Entity => Page("entities", Entities, "name", "kind", "name COLLATE NOCASE", Entity),
            _ => Page("life_events", Events, "title", "notes", "date", Event),
        };

        Found<SharedRecord> Page<T>(string table, string sql, string label, string detail, string order, Func<SqliteDataReader, Row<T>> map)
            where T : SharedRecord
        {
            var rows = database.QueryReadable(table, sql
                + $"WHERE {label} LIKE $like ESCAPE '\\' OR {detail} LIKE $like ESCAPE '\\' ORDER BY {order}, id LIMIT 50 OFFSET $offset",
                map, ("$like", Like(text)), ("$offset", offset));
            return new([.. rows.Select(row => row.Record)], rows.Count == 0 ? 0 : rows[0].Matches - offset - rows.Count);
        }
    }

    private static string Table(RecordType type) => type switch
    {
        RecordType.Contact => "contacts",
        RecordType.Entity => "entities",
        _ => "life_events",
    };

    public bool Confirm(RecordType type, Guid id, DateTimeOffset writtenAt) => database.Execute(
        $"UPDATE {Table(type)} SET untrusted = 0 WHERE id = $id AND written_at = $at AND untrusted = 1",
        ("$id", id), ("$at", writtenAt)) == 1;

    public SharedRecord? Find(RecordType type, Guid id) => type switch
    {
        RecordType.Contact => Find(Contacts, Contact, id),
        RecordType.Entity => Find(Entities, Entity, id),
        _ => Find(Events, Event, id),
    };

    public Found<Contact> SearchContacts(string text) => Search(
        "contacts", Contacts + "WHERE name LIKE $like ESCAPE '\\' OR notes LIKE $like ESCAPE '\\' ORDER BY name COLLATE NOCASE, id",
        Contact, ("$like", Like(text)));

    public Found<Entity> SearchEntities(string text) => Search(
        "entities", Entities + "WHERE name LIKE $like ESCAPE '\\' OR kind LIKE $like ESCAPE '\\' ORDER BY name COLLATE NOCASE, id",
        Entity, ("$like", Like(text)));

    public Found<LifeEvent> EventsOf(Guid contactId) => Search(
        "life_events", Events + "WHERE id IN (SELECT life_event_id FROM life_event_contacts WHERE contact_id = $contact) ORDER BY date, id",
        Event, ("$contact", contactId));

    public Found<LifeEvent> EventsBetween(DateOnly from, DateOnly to) =>
        Search("life_events", Events + "WHERE date BETWEEN $from AND $to ORDER BY date, id", Event, ("$from", from), ("$to", to));

    public IReadOnlyList<SharedRecord> FollowedBy(Guid botId, DateOnly until) => Every(
        "WHERE follow_up_on <= $until AND id IN (SELECT record_id FROM follow_up_bots WHERE bot_id = $bot) ORDER BY follow_up_on, id",
        "", ("$until", until), ("$bot", botId));

    public IReadOnlyList<SharedRecord> Upcoming(DateOnly from, DateOnly to) => Every(
        "WHERE follow_up_on BETWEEN $from AND $to", " OR date BETWEEN $from AND $to OR yearly = 1", ("$from", from), ("$to", to));

    public IReadOnlyDictionary<Guid, string> ContactNames(IReadOnlyCollection<Guid>? ids) => database.Query(
        "SELECT id, name FROM contacts WHERE $ids IS NULL OR id IN (SELECT value FROM json_each($ids))", r => (Id: r.Id(0), Name: r.GetString(1)),
        ("$ids", ids is null ? null : JsonSerializer.Serialize(ids))).ToDictionary(contact => contact.Id, contact => contact.Name);

    public bool TryDelete(RecordType type, Guid id, Guid? actionId, DateTimeOffset at, DateTimeOffset? expected = null) => database.InTransaction(connection =>
    {
        var table = Table(type);
        if (connection.Query($"SELECT 1 FROM {table} WHERE id = $id AND ($at IS NULL OR written_at = $at)", r => r.GetInt32(0),
            ("$id", id), ("$at", expected)).Count == 0 || !End(connection, actionId, at))
        {
            return false;
        }

        connection.Execute("DELETE FROM follow_up_bots WHERE record_id = $id", ("$id", id));
        return connection.Execute($"DELETE FROM {table} WHERE id = $id", ("$id", id)) == 1;
    });

    public bool TrySave(SharedRecord record, Guid? actionId, DateTimeOffset at, DateTimeOffset? expected = null) => database.InTransaction(connection =>
    {
        if (expected.HasValue)
        {
            var type = record switch { Contact _ => RecordType.Contact, Entity _ => RecordType.Entity, _ => RecordType.Event };
            if (connection.Query($"SELECT 1 FROM {Table(type)} WHERE id = $id AND written_at = $at",
                r => r.GetInt32(0), ("$id", record.Id), ("$at", expected)).Count == 0)
            {
                return false;
            }
        }

        if (!End(connection, actionId, at))
        {
            return false;
        }

        switch (record)
        {
            case Contact contact:
                Save(connection, "contacts", contact, ("name", contact.Name), ("notes", contact.Notes));
                break;
            case Entity entity:
                Save(connection, "entities", entity, ("name", entity.Name), ("kind", entity.Kind));
                break;
            case LifeEvent happens:
                Save(
                    connection, "life_events", happens,
                    ("date", happens.Date), ("title", happens.Title), ("notes", happens.Notes), ("yearly", happens.Yearly));
                connection.Execute("DELETE FROM life_event_contacts WHERE life_event_id = $id", ("$id", happens.Id));
                foreach (var contact in happens.ContactIds)
                {
                    // One that was deleted since is left out.
                    connection.Execute(
                        "INSERT INTO life_event_contacts (life_event_id, contact_id) SELECT $id, id FROM contacts WHERE id = $contact",
                        ("$id", happens.Id), ("$contact", contact));
                }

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

    /// <summary>Ends the running action, if there is one. False when it no longer runs.</summary>
    private static bool End(SqliteConnection connection, Guid? actionId, DateTimeOffset at) => actionId is null || connection.Execute(
        "UPDATE actions SET state = 'Done', ended_at = $at WHERE id = $id AND state = 'Running'", ("$id", actionId), ("$at", at)) == 1;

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

    private static Row<Entity> Entity(SqliteDataReader r) => Read(r, 3, (followUp, writer, source, at, untrusted) =>
        new Entity(r.Id(0), r.GetString(1), r.GetString(2), followUp, writer, source, at, untrusted));

    private static Row<LifeEvent> Event(SqliteDataReader r) => Read(r, 6, (followUp, writer, source, at, untrusted) =>
        new LifeEvent(
            r.Id(0), Day(r.GetString(1)), r.GetString(2), r.GetString(3), r.GetBoolean(4), Ids(r.TextOrNull(5)), followUp, writer, source, at,
            untrusted));

    private static DateOnly Day(string text) => DateOnly.ParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static List<Guid> Ids(string? text) => [.. (text ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries).Select(Guid.Parse)];

    /// <param name="at">Where the common columns begin.</param>
    private static Row<T> Read<T>(SqliteDataReader r, int at, Func<FollowUp?, Guid?, string, DateTimeOffset, bool, T> make) => new(
        make(
            r.TextOrNull(at) is { } on
                ? new(Day(on), Ids(r.TextOrNull(at + 5)))
                : null,
            r.GetString(at + 1) is var writer && writer == Owner ? null : Guid.Parse(writer),
            r.GetString(at + 2), Database.Time(r.GetString(at + 3)), r.GetBoolean(at + 4)),
        r.GetInt32(at + 6));

    /// <summary>The records of every type that meet a condition, to which <paramref name="orEvent"/> adds for life events.</summary>
    private IReadOnlyList<SharedRecord> Every(string condition, string orEvent, params (string, object?)[] parameters)
    {
        return [.. All("contacts", Contacts, Contact), .. All("entities", Entities, Entity), .. All("life_events", Events, Event, orEvent)];

        IEnumerable<SharedRecord> All<T>(string table, string sql, Func<SqliteDataReader, Row<T>> map, string more = "") where T : SharedRecord =>
            database.QueryReadable(table, sql + condition + more, map, parameters).Select(row => row.Record);
    }

    private T? Find<T>(string sql, Func<SqliteDataReader, Row<T>> map, Guid id) where T : SharedRecord =>
        database.Query(sql + "WHERE id = $id", map, ("$id", id)).SingleOrDefault()?.Record;

    private Found<T> Search<T>(string table, string sql, Func<SqliteDataReader, Row<T>> map, params (string, object?)[] parameters)
        where T : SharedRecord
    {
        var rows = database.QueryReadable(table, sql + " LIMIT $most", map, [.. parameters, ("$most", Found<T>.Most)]);
        return new([.. rows.Select(row => row.Record)], rows.Count == 0 ? 0 : rows[0].Matches - rows.Count);
    }

    private sealed record Row<T>(T Record, int Matches);
}
