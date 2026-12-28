using System.Globalization;
using TuttiBot.Application.Changes;
using TuttiBot.Application.Settings;

namespace TuttiBot.Application.Engine;

/// <summary>The owner has read what leaves the computer. No job is sent before (L2-053).</summary>
public sealed class DataConsent(ISettingStore settings, RequestSignals signals, ChangeFeed changes, TimeProvider clock)
{
    public DateTimeOffset? GivenAt => settings.Get(SettingKeys.DataAcknowledgedAt) is { } at
        ? DateTimeOffset.Parse(at, CultureInfo.InvariantCulture)
        : null;

    public bool Given => GivenAt is not null;

    public void Give()
    {
        if (Given)
        {
            return;
        }

        settings.Set(SettingKeys.DataAcknowledgedAt, clock.GetUtcNow().ToString("O", CultureInfo.InvariantCulture));
        signals.SendNow();
        changes.Publish("health");
    }
}
