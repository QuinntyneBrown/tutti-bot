using TuttiBot.Domain.Engine;

namespace TuttiBot.Application.Engine;

public interface IEngineRequestStore
{
    void Add(EngineRequest request);

    EngineRequest? Find(Guid id);

    /// <summary>Withdrawn requests whose job is not known to have ended.</summary>
    IReadOnlyList<EngineRequest> Withdrawn();

    /// <summary>The latest attempt of a wake-up's thinking step.</summary>
    EngineRequest? FindStep(Guid wakeUpId, int step);

    /// <summary>Every thinking job of a wake-up, retries included.</summary>
    IReadOnlyList<EngineRequest> Thinking(Guid wakeUpId);

    /// <summary>The latest attempt of the job an action started.</summary>
    EngineRequest? FindForAction(Guid actionId);

    /// <summary>Requests, none withdrawn, that have no job ID yet and are due to be sent, oldest first.</summary>
    IReadOnlyList<EngineRequest> DueToSend(DateTimeOffset now);

    IReadOnlyList<EngineRequest> Accepted();

    void Save(EngineRequest request);

    /// <summary>Ended requests that have no handled time yet, oldest first.</summary>
    IReadOnlyList<EngineRequest> Unhandled();

    /// <summary>Saves the retry of an ended request and marks that one as handled, unless it already was, in one transaction.</summary>
    void Replace(EngineRequest ended, EngineRequest retry);

    /// <summary>Saves when the request was handled; a time already saved stays.</summary>
    void MarkHandled(Guid id, DateTimeOffset at);
}
