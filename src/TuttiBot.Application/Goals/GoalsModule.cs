using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application.Actions;
using TuttiBot.Application.Think;

namespace TuttiBot.Application.Goals;

public sealed class GoalsModule : IServiceModule
{
    public void AddServices(IServiceCollection services)
    {
        services.AddSingleton<GoalService>();
        services.AddSingleton<IPromptSection, GoalsSection>();
        services.AddSingleton<IActionKind, GoalProgressKind>();
        services.AddSingleton<IActionHandler, GoalProgressHandler>();
        services.AddSingleton<IActionKind, GoalChangeKind>();
        services.AddSingleton<IActionTarget, GoalChangeTarget>();
        services.AddSingleton<IActionHandler, GoalChangeHandler>();
    }
}
