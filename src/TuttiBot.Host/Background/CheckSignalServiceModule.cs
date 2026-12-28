using TuttiBot.Application;

namespace TuttiBot.Host.Background;

public sealed class CheckSignalServiceModule : IServiceModule
{
    public void AddServices(IServiceCollection services) => services.AddHostedService<CheckSignalService>();
}
