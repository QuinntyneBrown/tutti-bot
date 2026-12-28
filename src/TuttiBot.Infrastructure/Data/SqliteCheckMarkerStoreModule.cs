using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application;
using TuttiBot.Application.Changes;

namespace TuttiBot.Infrastructure.Data;

public sealed class SqliteCheckMarkerStoreModule : IServiceModule
{
    public void AddServices(IServiceCollection services) => services.AddSingleton<ICheckMarkerStore, SqliteCheckMarkerStore>();
}
