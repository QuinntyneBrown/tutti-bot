using Microsoft.Extensions.DependencyInjection;

namespace TuttiBot.Application.Changes;

public sealed class ChangesModule : IServiceModule
{
    public void AddServices(IServiceCollection services)
    {
        services.AddSingleton<ChangeFeed>();
        services.AddSingleton<CheckRunner>();
    }
}
