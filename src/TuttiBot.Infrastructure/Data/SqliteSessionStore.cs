using TuttiBot.Application.Security;

namespace TuttiBot.Infrastructure.Data;

public sealed class SqliteSessionStore(Database database) : ISessionStore
{
    public void Add(Session session) => database.Execute(
        "INSERT INTO sessions (id_hash, token_hash, last_used_at) VALUES ($id, $token, $at)",
        ("$id", session.IdHash), ("$token", session.TokenHash), ("$at", session.LastUsedAt));

    public Session? Find(string idHash) => database.Query(
        "SELECT id_hash, token_hash, last_used_at FROM sessions WHERE id_hash = $id",
        r => new Session(r.GetString(0), r.GetString(1), Database.Time(r.GetString(2))), ("$id", idHash)).SingleOrDefault();

    public void Touch(string idHash, DateTimeOffset at) => database.Execute(
        "UPDATE sessions SET last_used_at = $at WHERE id_hash = $id", ("$id", idHash), ("$at", at));

    public void Remove(string idHash) => database.Execute("DELETE FROM sessions WHERE id_hash = $id", ("$id", idHash));
}
