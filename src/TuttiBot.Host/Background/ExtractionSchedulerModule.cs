using TuttiBot.Application;

namespace TuttiBot.Host.Background;

public sealed class ExtractionSchedulerModule : IServiceModule
{
    public void AddServices(IServiceCollection services) => services.AddHostedService<ExtractionScheduler>();
}
