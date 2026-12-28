using TuttiBot.Application;

namespace TuttiBot.Host.Background;

public sealed class FolderWatcherModule : IServiceModule
{
    public void AddServices(IServiceCollection services) => services.AddHostedService<FolderWatcher>();
}
