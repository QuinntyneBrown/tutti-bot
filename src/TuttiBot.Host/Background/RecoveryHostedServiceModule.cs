using TuttiBot.Application;

namespace TuttiBot.Host.Background;

public sealed class RecoveryHostedServiceModule : IServiceModule
{
    public void AddServices(IServiceCollection services) => services.AddHostedService<RecoveryHostedService>();
}
