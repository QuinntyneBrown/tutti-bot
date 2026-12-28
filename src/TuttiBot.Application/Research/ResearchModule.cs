using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application.Actions;
using TuttiBot.Application.Changes;
using TuttiBot.Application.Engine;

namespace TuttiBot.Application.Research;

public sealed class ResearchModule : IServiceModule
{
    public void AddServices(IServiceCollection services)
    {
        services.AddSingleton<ContainmentRecord>();
        services.AddSingleton<ICheck, ResearchTimeCheck>();
        services.AddSingleton<IActionKind, ResearchRunKind>();
        services.AddSingleton<IActionTarget, ResearchTarget>();
        services.AddSingleton<IActionHandler, ResearchRunHandler>();
        services.AddSingleton<IJobResultHandler, ResearchResultHandler>();
    }
}
