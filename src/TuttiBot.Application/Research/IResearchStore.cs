namespace TuttiBot.Application.Research;

/// <summary>Results stay apart from messages and memories, since all of them are text from the web (L2-052).</summary>
public interface IResearchStore
{
    /// <summary>The bot's own items among <paramref name="ids"/>.</summary>
    IReadOnlyList<WatchFields> Watched(Guid botId, IReadOnlyCollection<Guid> ids);

    /// <summary>Saves the result and its prices and marks its action Done, in one transaction and only once.</summary>
    void Save(ResearchResult result, Guid? actionId);

    /// <summary>The result of the request with this ID.</summary>
    ResearchResult? Find(Guid id);

    /// <summary>The bot's results, newest first.</summary>
    IReadOnlyList<ResearchResult> Latest(Guid botId, int limit);
}
