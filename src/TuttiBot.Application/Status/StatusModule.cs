using Microsoft.Extensions.DependencyInjection;

namespace TuttiBot.Application.Status;

public sealed class StatusModule : IServiceModule
{
    public void AddServices(IServiceCollection services)
    {
        services.AddSingleton<ProfileStatus>();
        services.AddSingleton<IStatusSource, ProfileCondition>();
        services.AddSingleton<IStatusSource, EngineStatusSource>();
        services.AddSingleton<IStatusSource, AgentStatusSource>();
        services.AddSingleton<IStatusSource, SecretStoreStatusSource>();
    }
}
