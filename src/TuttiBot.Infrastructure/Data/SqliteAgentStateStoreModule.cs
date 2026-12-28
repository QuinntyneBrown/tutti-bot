using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application;
using TuttiBot.Application.Engine;

namespace TuttiBot.Infrastructure.Data;

public sealed class SqliteAgentStateStoreModule : IServiceModule
{
    public void AddServices(IServiceCollection services) => services.AddSingleton<IAgentStateStore, SqliteAgentStateStore>();
}
