using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application.Think;

namespace TuttiBot.Application.Goals;

public sealed class GoalsModule : IServiceModule
{
    public void AddServices(IServiceCollection services)
    {
        services.AddSingleton<GoalService>();
        services.AddSingleton<IPromptSection, GoalsSection>();
    }
}
