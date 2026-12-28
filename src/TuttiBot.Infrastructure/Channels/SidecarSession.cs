using System.Security.Cryptography;
using System.Text;

namespace TuttiBot.Infrastructure.Channels;

/// <summary>The secret and port of the sidecar that is running now. Both change with every start.</summary>
public sealed class SidecarSession
{
    private volatile string? secret;
    private volatile int port;
    private TaskCompletionSource listening = Unset();
    private TaskCompletionSource hurried = Unset();

    public string? Secret => secret;

    public int Port => port;

    public string Begin()
    {
        port = 0;
        return secret = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
    }

    public void Listening(int on)
    {
        port = on;
        Volatile.Read(ref listening).TrySetResult();
    }

    public void End()
    {
        secret = null;
        port = 0;
        Volatile.Write(ref listening, Unset());
    }

    /// <summary>Ends a wait for the next start, and waits until the sidecar listens.</summary>
    public Task ReadyAsync(CancellationToken cancellation)
    {
        var ready = Volatile.Read(ref listening).Task;
        if (!ready.IsCompleted)
        {
            Volatile.Read(ref hurried).TrySetResult();
        }

        return ready.WaitAsync(cancellation);
    }

    /// <summary>Waits before the next start, unless somebody needs the sidecar sooner.</summary>
    public async Task RestAsync(TimeSpan delay, TimeProvider time, CancellationToken cancellation)
    {
        Volatile.Write(ref hurried, Unset());
        using var rest = CancellationTokenSource.CreateLinkedTokenSource(cancellation);
        await Task.WhenAny(Task.Delay(delay, time, rest.Token), Volatile.Read(ref hurried).Task);
        await rest.CancelAsync();
        cancellation.ThrowIfCancellationRequested();
    }

    /// <summary>Compared in constant time.</summary>
    public bool Accepts(string? authorization) =>
        secret is { } current && authorization is not null && CryptographicOperations.FixedTimeEquals(
            SHA256.HashData(Encoding.UTF8.GetBytes(authorization)),
            SHA256.HashData(Encoding.UTF8.GetBytes($"Bearer {current}")));

    private static TaskCompletionSource Unset() => new(TaskCreationOptions.RunContinuationsAsynchronously);
}
