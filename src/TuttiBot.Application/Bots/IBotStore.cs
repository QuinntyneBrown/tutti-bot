using TuttiBot.Domain.Bots;

namespace TuttiBot.Application.Bots;

public interface IBotStore
{
    IReadOnlyList<Bot> List();

    Bot? Find(Guid id);

    /// <summary>The bot made first, or null while there is none.</summary>
    Bot? First();

    /// <summary>Saves a new bot, and refuses a name another bot has, ignoring case.</summary>
    void Add(Bot bot);

    /// <summary>Saves the name, purpose and agents file, and refuses a name another bot has.</summary>
    void Update(Bot bot);

    /// <summary>Saves the limits only.</summary>
    void SaveLimits(Guid id, BotLimits limits);
}
