using TuttiBot.Application.Actions;

namespace TuttiBot.Host.Background;

/// <summary>Expires requests while the host runs. The start ran it once before the host listened.</summary>
public sealed class ApprovalExpiryService(ApprovalExpiry expiry, TimeProvider clock, ILogger<ApprovalExpiryService> logger)
    : RepeatingService(logger)
{
    protected override Task RunOnceAsync(CancellationToken stopping)
    {
        expiry.Run();
        return Task.CompletedTask;
    }

    protected override Task PauseAsync(CancellationToken stopping) => Task.Delay(TimeSpan.FromMinutes(1), clock, stopping);
}
