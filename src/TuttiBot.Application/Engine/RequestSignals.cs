using System.Collections.Concurrent;
using TuttiBot.Domain.Engine;

namespace TuttiBot.Application.Engine;

/// <summary>Lets the sender, the follower and the waiting bot runners tell each other that something moved.</summary>
public sealed class RequestSignals(IEngineRequestStore requests)
{
    private readonly ConcurrentDictionary<Guid, TaskCompletionSource> ended = new();
    private readonly SemaphoreSlim send = new(0, 1);
    private readonly SemaphoreSlim follow = new(0, 1);

    public void SendNow() => Signal(send);

    public Task WaitForSendAsync(TimeSpan atMost, CancellationToken cancellation) => send.WaitAsync(atMost, cancellation);

    /// <summary>A job was created, so it needs a stream.</summary>
    public void FollowNow() => Signal(follow);

    public Task WaitForFollowAsync(TimeSpan atMost, CancellationToken cancellation) => follow.WaitAsync(atMost, cancellation);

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
            if (request.Ended || request.Withdrawn)
            {
                return request;
            }

            await waiter.Task.WaitAsync(cancellation);
        }
    }

    private static void Signal(SemaphoreSlim signal)
    {
        try
        {
            signal.Release();
        }
        catch (SemaphoreFullException)
        {
            // Already signalled.
        }
    }
}
