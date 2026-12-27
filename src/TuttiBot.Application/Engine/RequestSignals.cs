using System.Collections.Concurrent;
using TuttiBot.Domain.Engine;

namespace TuttiBot.Application.Engine;

/// <summary>Lets the sender, the follower and the waiting bot runners tell each other that something moved.</summary>
public sealed class RequestSignals(IEngineRequestStore requests)
{
    private readonly ConcurrentDictionary<Guid, TaskCompletionSource> ended = new();
    private readonly SemaphoreSlim send = new(0, 1);

    public void SendNow()
    {
        try
        {
            send.Release();
        }
        catch (SemaphoreFullException)
        {
            // Already signalled.
        }
    }

    public Task WaitForSendAsync(TimeSpan atMost, CancellationToken cancellation) => send.WaitAsync(atMost, cancellation);

    public void Ended(Guid requestId)
    {
        if (ended.TryRemove(requestId, out var waiter))
        {
            waiter.TrySetResult();
        }
    }

    public async Task<EngineRequest> WhenEndedAsync(Guid requestId, CancellationToken cancellation)
    {
        while (true)
        {
            // Register before reading, so that an end between the two is not missed.
            var waiter = ended.GetOrAdd(requestId, _ => new(TaskCreationOptions.RunContinuationsAsynchronously));
            var request = requests.Find(requestId) ?? throw new InvalidOperationException($"No request {requestId}.");
            if (request.Ended)
            {
                return request;
            }

            await waiter.Task.WaitAsync(cancellation);
        }
    }
}
