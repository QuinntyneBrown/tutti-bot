using Microsoft.Extensions.DependencyInjection;

namespace TuttiBot.Application.Recovery;

public sealed class RecoveryModule : IServiceModule
{
    public void AddServices(IServiceCollection services)
    {
        services.AddSingleton<RecoveryService>();
        services.AddSingleton<IRecoveryStep, ExpiredApprovalsStep>();
        services.AddSingleton<IRecoveryStep, ApprovedActionsStep>();
        services.AddSingleton<IRecoveryStep, WakeUpsStep>();
    }
}
