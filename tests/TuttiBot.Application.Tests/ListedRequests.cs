using TuttiBot.Application.Engine;
using TuttiBot.Domain.Engine;

namespace TuttiBot.Application.Tests;

/// <summary>A request store over a list.</summary>
internal sealed class ListedRequests : IEngineRequestStore
{
    private readonly List<EngineRequest> all = [];
    private readonly HashSet<Guid> handled = [];

    public IReadOnlyList<EngineRequest> All => all;

    public void Add(EngineRequest request) => all.Add(request);

    public EngineRequest? Find(Guid id) => all.SingleOrDefault(r => r.Id == id);

    public EngineRequest? FindStep(Guid wakeUpId, int step) => all.LastOrDefault(r => r.WakeUpId == wakeUpId && r.Step == step);

    public IReadOnlyList<EngineRequest> Thinking(Guid wakeUpId) =>
        [.. all.Where(r => r.WakeUpId == wakeUpId && r.Purpose == RequestPurpose.Think)];

    public EngineRequest? FindForAction(Guid actionId) => all.LastOrDefault(r => r.ActionId == actionId);

    public IReadOnlyList<EngineRequest> DueToSend(DateTimeOffset now) =>
        [.. all.Where(r => !r.Withdrawn && r.State is RequestState.Saved or RequestState.Sending or RequestState.Unknown && !(r.NextTryAt > now))];

    public IReadOnlyList<EngineRequest> Withdrawn() => [.. all.Where(r => r.Withdrawn && !r.Ended)];

    public IReadOnlyList<EngineRequest> Accepted() => [.. all.Where(r => r.State == RequestState.Accepted)];

    public void Save(EngineRequest request) => all[all.FindIndex(r => r.Id == request.Id)] = request;

    public IReadOnlyList<EngineRequest> Unhandled() => [.. all.Where(r => r.Ended && !handled.Contains(r.Id))];

    public void Replace(EngineRequest ended, EngineRequest retry) => throw new NotSupportedException();

    public void MarkHandled(Guid id, DateTimeOffset at) => handled.Add(id);
}
