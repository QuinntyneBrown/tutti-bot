using TuttiBot.Application;

namespace TuttiBot.Host.Background;

public sealed class ResearchSchedulerModule : IServiceModule
{
    public void AddServices(IServiceCollection services) => services.AddHostedService<ResearchScheduler>();
}
