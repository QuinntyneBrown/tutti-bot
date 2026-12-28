using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application;
using TuttiBot.Application.Changes;

namespace TuttiBot.Infrastructure.Data;

public sealed class SqliteWatchedFoldersModule : IServiceModule
{
    public void AddServices(IServiceCollection services) => services.AddSingleton<IWatchedFolders, SqliteWatchedFolders>();
}
