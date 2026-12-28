using TuttiBot.Application.Settings;

namespace TuttiBot.Application.Tests;

internal sealed class InMemorySettings : ISettingStore
{
    private readonly Dictionary<string, string> values = [];

    public string? Get(string key) => values.GetValueOrDefault(key);

    public void Set(string key, string value) => values[key] = value;
}
