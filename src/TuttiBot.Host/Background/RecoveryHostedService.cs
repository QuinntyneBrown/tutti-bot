using TuttiBot.Application.Recovery;

namespace TuttiBot.Host.Background;

/// <summary>Takes up unfinished work before any other service starts and before the host listens.</summary>
public sealed class RecoveryHostedService(RecoveryService recovery) : IHostedLifecycleService
{
    public Task StartingAsync(CancellationToken cancellationToken)
    {
        recovery.Run();
        return Task.CompletedTask;
    }

    public Task StartAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    public Task StartedAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    public Task StoppingAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    public Task StoppedAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
