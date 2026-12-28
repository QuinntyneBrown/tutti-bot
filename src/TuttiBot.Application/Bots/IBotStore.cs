using TuttiBot.Domain.Bots;

namespace TuttiBot.Application.Bots;

public interface IBotStore
{
    IReadOnlyList<Bot> List();

    Bot? Find(Guid id);

    /// <summary>Saves a new bot, and refuses a name another bot has, ignoring case.</summary>
    void Add(Bot bot);

    /// <summary>Saves the name, purpose and agents file, and refuses a name another bot has.</summary>
    void Update(Bot bot);
}
