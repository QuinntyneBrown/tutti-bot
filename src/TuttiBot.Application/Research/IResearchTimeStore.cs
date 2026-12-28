using TuttiBot.Domain.Bots;

namespace TuttiBot.Application.Research;

public interface IResearchTimeStore
{
    /// <summary>In order of the day.</summary>
    IReadOnlyList<ResearchTime> List(Guid botId);

    /// <summary>Makes these the bot's times. One that it already had keeps the time it was set at.</summary>
    void Replace(Guid botId, IReadOnlyCollection<ResearchTime> times);
}
