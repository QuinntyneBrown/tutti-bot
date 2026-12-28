using TuttiBot.Application;

namespace TuttiBot.Host.Background;

public sealed class HeartbeatServiceModule : IServiceModule
{
    public void AddServices(IServiceCollection services) => services.AddHostedService<HeartbeatService>();
}
