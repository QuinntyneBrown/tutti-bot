using Microsoft.Extensions.DependencyInjection;

namespace TuttiBot.Application.Engine;

public sealed class EngineModule : IServiceModule
{
    public void AddServices(IServiceCollection services)
    {
        services.AddSingleton<EngineStatus>();
        services.AddSingleton<JobFactory>();
        services.AddSingleton<RequestPlanner>();
        services.AddSingleton<RequestSignals>();
        services.AddSingleton<EngineSender>();
        services.AddSingleton<JobResultDispatcher>();
        services.AddSingleton<EngineFollower>();
    }
}
