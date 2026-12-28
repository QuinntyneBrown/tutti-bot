using TuttiBot.Application.Channels;

namespace TuttiBot.Infrastructure.Data;

public sealed class SqliteSystemNoticeStore(Database database, TimeProvider clock) : ISystemNoticeStore
{
    public IReadOnlyList<string> Open() =>
        database.Query("SELECT kind FROM notices WHERE ended_at IS NULL", row => row.GetString(0));

    public void Raise(string kind, string text) => database.InTransaction(connection =>
    {
        var id = Guid.NewGuid();
        connection.Execute(
            "INSERT INTO notices (id, kind, dedupe_key, text, at) VALUES ($id, $kind, $key, $text, $now)",
            ("$id", id), ("$kind", kind), ("$key", $"{kind}:{id:N}"), ("$text", text), ("$now", clock.GetUtcNow()));
        SqliteDeliveryStore.RouteNotice(connection, id);
    });

    public void End(string kind) => database.Execute(
        "UPDATE notices SET ended_at = $now WHERE kind = $kind AND ended_at IS NULL", ("$kind", kind), ("$now", clock.GetUtcNow()));
}
