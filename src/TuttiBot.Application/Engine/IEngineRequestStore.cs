using TuttiBot.Domain.Engine;

namespace TuttiBot.Application.Engine;

public interface IEngineRequestStore
{
    void Add(EngineRequest request);

    EngineRequest? Find(Guid id);

    /// <summary>The latest attempt of a wake-up's thinking step.</summary>
    EngineRequest? FindStep(Guid wakeUpId, int step);

    /// <summary>Every thinking job of a wake-up, retries included.</summary>
    IReadOnlyList<EngineRequest> Thinking(Guid wakeUpId);

    /// <summary>The latest attempt of the job an action started.</summary>
    EngineRequest? FindForAction(Guid actionId);

    /// <summary>Requests that have no job ID yet and are due to be sent, oldest first.</summary>
    IReadOnlyList<EngineRequest> DueToSend(DateTimeOffset now);

    IReadOnlyList<EngineRequest> Accepted();

    void Save(EngineRequest request);

    /// <summary>Ended requests that have no handled time yet, oldest first.</summary>
    IReadOnlyList<EngineRequest> Unhandled();

    /// <summary>Saves when the request was handled; a time already saved stays.</summary>
    void MarkHandled(Guid id, DateTimeOffset at);
}
