using Microsoft.Extensions.DependencyInjection;

namespace TuttiBot.Application.Engine;

public sealed class CallbackModule : IServiceModule
{
    public void AddServices(IServiceCollection services)
    {
        services.AddSingleton<CallbackSecret>();
        services.AddSingleton<CallbackReceiver>();
    }
}
