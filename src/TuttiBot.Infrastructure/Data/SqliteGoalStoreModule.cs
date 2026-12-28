using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application;
using TuttiBot.Application.Goals;

namespace TuttiBot.Infrastructure.Data;

public sealed class SqliteGoalStoreModule : IServiceModule
{
    public void AddServices(IServiceCollection services) => services.AddSingleton<IGoalStore, SqliteGoalStore>();
}
