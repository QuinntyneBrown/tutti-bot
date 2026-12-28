using System.Globalization;
using TuttiBot.Application.Changes;
using TuttiBot.Application.Settings;

namespace TuttiBot.Application.Engine;

/// <summary>What the last call to Tutti showed, for the health screen and the banners.</summary>
public sealed class EngineStatus(ChangeFeed changes, ISettingStore settings, EngineGate gate, TimeProvider clock)
{
    private DateTimeOffset? readAt;
    private DateTimeOffset? savedAt;
    private EngineState state;

    public EngineState State => gate.TokenRejected ? EngineState.TokenRejected : state;

    public DateTimeOffset? CheckedAt { get; private set; }

    /// <summary>When Tutti last answered, also before a restart.</summary>
    public DateTimeOffset? ReadAt => readAt ?? (settings.Get(SettingKeys.EngineReadAt) is { } saved
        ? DateTimeOffset.Parse(saved, CultureInfo.InvariantCulture)
        : null);

    public void Report(EngineState seen)
    {
        var now = clock.GetUtcNow();
        CheckedAt = now;
        if (seen == EngineState.Connected)
        {
            readAt = now;
            // Every poll reports; a restart needs the time only to the minute.
            if (savedAt is null || now - savedAt >= TimeSpan.FromMinutes(1))
            {
                savedAt = now;
                settings.Set(SettingKeys.EngineReadAt, now.ToString("O", CultureInfo.InvariantCulture));
            }
        }

        if (state != seen)
        {
            state = seen;
            changes.Publish("health");
        }
    }
}
