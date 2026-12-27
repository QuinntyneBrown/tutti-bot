using Microsoft.Extensions.DependencyInjection;

namespace TuttiBot.Application.Actions;

public sealed class ActionsModule : IServiceModule
{
    public void AddServices(IServiceCollection services)
    {
        services.AddSingleton<IActionHandler, MessageOwnerHandler>();
        services.AddSingleton<ActionGate>();
    }
}
