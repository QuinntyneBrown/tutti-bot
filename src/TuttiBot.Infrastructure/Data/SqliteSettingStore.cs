using TuttiBot.Application.Settings;

namespace TuttiBot.Infrastructure.Data;

public sealed class SqliteSettingStore(Database database) : ISettingStore
{
    public string? Get(string key) =>
        database.Query("SELECT value FROM settings WHERE key = $key", r => r.GetString(0), ("$key", key)).SingleOrDefault();

    public void Set(string key, string value) => database.Execute(
        "INSERT INTO settings (key, value) VALUES ($key, $value) ON CONFLICT (key) DO UPDATE SET value = $value",
        ("$key", key), ("$value", value));
}
