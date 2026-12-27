using TuttiBot.Application;

namespace TuttiBot.Host.Background;

public sealed class BackgroundModule : IServiceModule
{
    public void AddServices(IServiceCollection services)
    {
        services.AddHostedService<BotRunner>();
        services.AddHostedService<EngineSenderService>();
        services.AddHostedService<EngineFollowerService>();
        services.AddHostedService<HeldReleaserService>();
        services.AddHostedService<SidecarSupervisor>();
    }
}
