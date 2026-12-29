using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application.Engine;
using TuttiBot.Application.Recovery;

namespace TuttiBot.Application.Actions;

public sealed class ActionsModule : IServiceModule
{
    public void AddServices(IServiceCollection services)
    {
        services.AddSingleton<IActionKind, MessageOwnerKind>();
        services.AddSingleton<IActionKind, MoneySpendKind>();
        services.AddSingleton<IActionKind, AccountSignupKind>();
        services.AddSingleton<IActionKind, PhotosEditKind>();
        services.AddSingleton<IActionKind, GeneralJobKind>();
        services.AddSingleton<ActionKindRegistry>();
        services.AddSingleton<IActionHandler, MessageOwnerHandler>();
        services.AddSingleton<IActionHandler, MoneySpendHandler>();
        services.AddSingleton<IActionHandler, AccountSignupHandler>();
        services.AddSingleton<IActionHandler, PhotosEditHandler>();
        services.AddSingleton<IActionHandler, GeneralJobHandler>();
        services.AddSingleton<IJobResultHandler, PhotosEditResultHandler>();
        services.AddSingleton<IJobResultHandler, GeneralJobResultHandler>();
        services.AddSingleton<ActionGate>();
        services.AddSingleton<PolicyService>();
        services.AddSingleton<ApprovalLifetime>();
        services.AddSingleton<ApprovalDrafter>();
        services.AddSingleton<ApprovalService>();
        services.AddSingleton<UnclearActions>();
        services.AddSingleton<IRecoveryStep, UnclearRecoveryStep>();
    }
}
