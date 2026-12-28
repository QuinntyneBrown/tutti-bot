using TuttiBot.Application.Settings;
using TuttiBot.Domain.Bots;

namespace TuttiBot.Application.Bots;

/// <summary>The bot that gets what is addressed to none: the one the owner chose, or else the first one made.</summary>
public sealed class DefaultBot(IBotStore bots, ISettingStore settings)
{
    /// <summary>Null only while there is no bot.</summary>
    public Bot? Find() => (Guid.TryParse(settings.Get(SettingKeys.DefaultBot), out var chosen) ? bots.Find(chosen) : null) ?? bots.First();
}
