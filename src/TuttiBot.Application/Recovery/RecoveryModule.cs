using Microsoft.Extensions.DependencyInjection;

namespace TuttiBot.Application.Recovery;

public sealed class RecoveryModule : IServiceModule
{
    public void AddServices(IServiceCollection services)
    {
        services.AddSingleton<RecoveryService>();
        services.AddSingleton<IRecoveryStep, DeliveriesStep>();
        services.AddSingleton<IRecoveryStep, ExpiredApprovalsStep>();
        services.AddSingleton<IRecoveryStep, RunningActionsStep>();
        services.AddSingleton<IRecoveryStep, WakeUpsStep>();
    }
}
