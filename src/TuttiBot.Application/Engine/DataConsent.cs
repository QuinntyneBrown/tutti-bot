using System.Globalization;
using TuttiBot.Application.Changes;
using TuttiBot.Application.Settings;

namespace TuttiBot.Application.Engine;

/// <summary>The owner has read what leaves the computer. No job is sent before (L2-053).</summary>
public sealed class DataConsent(ISettingStore settings, RequestSignals signals, ChangeFeed changes, TimeProvider clock)
{
    public bool Given => settings.Get(SettingKeys.DataAcknowledgedAt) is not null;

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
