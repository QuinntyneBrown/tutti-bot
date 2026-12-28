using Microsoft.Extensions.DependencyInjection;

namespace TuttiBot.Application.Changes;

public sealed class ChangesModule : IServiceModule
{
    public void AddServices(IServiceCollection services)
    {
        services.AddSingleton<ICheck, NewFileCheck>();
        services.AddSingleton<WatchedFolderService>();
        services.AddSingleton<ChangeFeed>();
        services.AddSingleton<CheckRunner>();
        services.AddSingleton<CheckSignals>();
        services.AddSingleton<ICheck, JobEndedCheck>();
        services.AddSingleton<ICheck, StalledJobCheck>();
    }
}
