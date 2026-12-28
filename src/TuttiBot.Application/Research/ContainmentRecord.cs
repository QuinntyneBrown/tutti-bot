using System.Text.Json;
using TuttiBot.Application.Changes;
using TuttiBot.Application.Settings;
using TuttiBot.Domain;

namespace TuttiBot.Application.Research;

/// <summary>The owner's own result of checking the research profile. Research waits for it (L2-051).</summary>
public sealed class ContainmentRecord(ISettingStore settings, ChangeFeed changes, TimeProvider clock)
{
    private static readonly string[] Clis = ["Claude Code", "Codex CLI"];

    public bool Passed => settings.Get(SettingKeys.ContainmentCheck) is { Length: > 0 };

    public PassedContainment? Last => settings.Get(SettingKeys.ContainmentCheck) is { Length: > 0 } saved
        ? JsonSerializer.Deserialize<PassedContainment>(saved, JsonSerializerOptions.Web)
        : null;

    public void Pass(string? cli, bool everyCheckHolds)
    {
        if (!Clis.Contains(cli))
        {
            throw new DomainException("cli", "Choose the CLI you checked.");
        }

        if (!everyCheckHolds)
        {
            throw new DomainException("checks", "Tick all four checks.");
        }

        Save(JsonSerializer.Serialize(new PassedContainment(cli!, clock.GetUtcNow()), JsonSerializerOptions.Web));
    }

    /// <summary>Another Tutti may have another profile of that name.</summary>
    public void Clear() => Save("");

    private void Save(string value)
    {
        settings.Set(SettingKeys.ContainmentCheck, value);
        changes.Publish("health");
    }
}
