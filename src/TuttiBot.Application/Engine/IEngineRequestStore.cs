using TuttiBot.Domain.Engine;

namespace TuttiBot.Application.Engine;

public interface IEngineRequestStore
{
    void Add(EngineRequest request);

    EngineRequest? Find(Guid id);

    /// <summary>The latest attempt of a wake-up's thinking step.</summary>
    EngineRequest? FindStep(Guid wakeUpId, int step);

    /// <summary>Requests that have no job ID yet and are due to be sent, oldest first.</summary>
    IReadOnlyList<EngineRequest> DueToSend(DateTimeOffset now);

    IReadOnlyList<EngineRequest> Accepted();

    void Save(EngineRequest request);
}
