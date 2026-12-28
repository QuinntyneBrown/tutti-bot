using TuttiBot.Application.Actions;

namespace TuttiBot.Host.Background;

public sealed class OutsideActionService(OutsideActions outside) : BackgroundService
{
    protected override Task ExecuteAsync(CancellationToken stoppingToken) => outside.RunAsync(stoppingToken);
}
