using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application.Actions;
using TuttiBot.Application.Changes;
using TuttiBot.Application.Think;

namespace TuttiBot.Application.Watch;

public sealed class WatchModule : IServiceModule
{
    public void AddServices(IServiceCollection services)
    {
        services.AddSingleton<WatchService>();
        services.AddSingleton<ICheck, WatchItemCheck>();
        services.AddSingleton<IPromptSection, WatchSection>();
        services.AddSingleton<IActionKind, WatchAddKind>();
        services.AddSingleton<IActionHandler, WatchAddHandler>();
        services.AddSingleton<IActionKind, WatchUpdateKind>();
        services.AddSingleton<IActionTarget, WatchUpdateTarget>();
        services.AddSingleton<IActionHandler, WatchUpdateHandler>();
    }
}
