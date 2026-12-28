using TuttiBot.Application;

namespace TuttiBot.Host.Background;

public sealed class DeliveryServiceModule : IServiceModule
{
    public void AddServices(IServiceCollection services) => services.AddHostedService<DeliveryService>();
}
