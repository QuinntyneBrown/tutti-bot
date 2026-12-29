using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application.Recovery;

namespace TuttiBot.Application.Actions;

public sealed class ActionsModule : IServiceModule
{
    public void AddServices(IServiceCollection services)
    {
        services.AddSingleton<IActionKind, MessageOwnerKind>();
        services.AddSingleton<IActionKind, MoneySpendKind>();
        services.AddSingleton<IActionKind, AccountSignupKind>();
        services.AddSingleton<ActionKindRegistry>();
        services.AddSingleton<IActionHandler, MessageOwnerHandler>();
        services.AddSingleton<IActionHandler, MoneySpendHandler>();
        services.AddSingleton<IActionHandler, AccountSignupHandler>();
        services.AddSingleton<ActionGate>();
        services.AddSingleton<PolicyService>();
        services.AddSingleton<ApprovalLifetime>();
        services.AddSingleton<ApprovalDrafter>();
        services.AddSingleton<ApprovalService>();
        services.AddSingleton<UnclearActions>();
        services.AddSingleton<IRecoveryStep, UnclearRecoveryStep>();
    }
}
