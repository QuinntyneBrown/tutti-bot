using System.Collections.Concurrent;

namespace TuttiBot.Application.Engine;

/// <summary>
/// Delegates schedules and workflows to Tutti when granted, falls back locally otherwise,
/// and only ever modifies or removes items it created (L2-032).
/// </summary>
public sealed class NativeScheduleCoordinator(IEngineClient engine)
{
    private readonly ConcurrentDictionary<Guid, string> ownedSchedules = new();
    private readonly ConcurrentDictionary<Guid, string> localSchedules = new();
    private readonly ConcurrentDictionary<Guid, string> ownedWorkflows = new();
    private readonly ConcurrentDictionary<Guid, string> localWorkflows = new();

    public IReadOnlyCollection<Guid> OwnedScheduleIds => ownedSchedules.Keys.ToArray();

    public IReadOnlyCollection<Guid> LocalScheduleIds => localSchedules.Keys.ToArray();

    public IReadOnlyCollection<Guid> OwnedWorkflowIds => ownedWorkflows.Keys.ToArray();

    public IReadOnlyCollection<Guid> LocalWorkflowIds => localWorkflows.Keys.ToArray();

    public async Task<CoordinatedItem> RegisterScheduleAsync(NativeScheduleSpec spec, CancellationToken cancellation)
    {
        var client = await engine.GetClientAsync(cancellation);
        if (client.CanManageSchedules)
        {
            var created = await engine.CreateScheduleAsync(spec, cancellation);
            ownedSchedules[created.Id] = created.Name;
            return new CoordinatedItem(created.Id, created.Name, Native: true);
        }

        var localId = Guid.NewGuid();
        localSchedules[localId] = spec.Name;
        return new CoordinatedItem(localId, spec.Name, Native: false);
    }

    public async Task<bool> RemoveScheduleAsync(Guid id, CancellationToken cancellation)
    {
        if (ownedSchedules.TryRemove(id, out _))
        {
            await engine.DeleteScheduleAsync(id, cancellation);
            return true;
        }

        return localSchedules.TryRemove(id, out _);
    }

    public async Task<CoordinatedItem> RegisterWorkflowAsync(NativeWorkflowSpec spec, CancellationToken cancellation)
    {
        var client = await engine.GetClientAsync(cancellation);
        if (client.CanManageWorkflows)
        {
            var created = await engine.CreateWorkflowAsync(spec, cancellation);
            ownedWorkflows[created.Id] = created.Name;
            return new CoordinatedItem(created.Id, created.Name, Native: true);
        }

        var localId = Guid.NewGuid();
        localWorkflows[localId] = spec.Name;
        return new CoordinatedItem(localId, spec.Name, Native: false);
    }

    public async Task<bool> RemoveWorkflowAsync(Guid id, CancellationToken cancellation)
    {
        if (ownedWorkflows.TryRemove(id, out _))
        {
            await engine.DeleteWorkflowAsync(id, cancellation);
            return true;
        }

        return localWorkflows.TryRemove(id, out _);
    }
}
