using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application.Bots;

namespace TuttiBot.Application.Engine;

public sealed class EngineModule : IServiceModule
{
    public void AddServices(IServiceCollection services)
    {
        services.AddSingleton<EngineGate>();
        services.AddSingleton<DataConsent>();
        services.AddSingleton<EngineStatus>();
        services.AddSingleton<EngineConnection>();
        services.AddSingleton<AgentStateMonitor>();
        services.AddSingleton<JobUpdates>();
        services.AddSingleton<JobReport>();
        services.AddSingleton<JobStreamSet>();
        services.AddSingleton<CallBudget>();
        services.AddSingleton<JobFactory>();
        services.AddSingleton<AnswerRetryPolicy>();
        services.AddSingleton<RequestPlanner>();
        services.AddSingleton<RequestSignals>();
        services.AddSingleton<EngineSender>();
        services.AddSingleton<NativeScheduleCoordinator>();
        services.AddSingleton<UncertainSendResolver>();
        services.AddSingleton<JobCanceller>();
        services.AddSingleton<JobResultDispatcher>();
        services.AddSingleton<EngineFollower>();
    }
}
