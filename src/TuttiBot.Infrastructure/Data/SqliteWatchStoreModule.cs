using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application;
using TuttiBot.Application.Watch;

namespace TuttiBot.Infrastructure.Data;

public sealed class SqliteWatchStoreModule : IServiceModule
{
    public void AddServices(IServiceCollection services) => services.AddSingleton<IWatchStore, SqliteWatchStore>();
}
