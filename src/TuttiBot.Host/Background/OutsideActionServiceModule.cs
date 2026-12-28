using TuttiBot.Application;
using TuttiBot.Application.Actions;

namespace TuttiBot.Host.Background;

public sealed class OutsideActionServiceModule : IServiceModule
{
    public void AddServices(IServiceCollection services)
    {
        services.AddSingleton<OutsideActions>();
        services.AddHostedService<OutsideActionService>();
    }
}
