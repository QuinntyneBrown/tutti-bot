using TuttiBot.Application.Engine;

namespace TuttiBot.Host.Background;

public sealed class EngineSenderService(EngineSender sender, RequestSignals signals, ILogger<EngineSenderService> logger)
    : RepeatingService(logger)
{
    protected override Task RunOnceAsync(CancellationToken stopping) => sender.SendDueAsync(stopping);

    protected override Task PauseAsync(CancellationToken stopping) =>
        signals.WaitForSendAsync(TimeSpan.FromMilliseconds(500), stopping);
}
