using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application;
using TuttiBot.Application.Bots;

namespace TuttiBot.Infrastructure.Data;

public sealed class SqliteBotEraserModule : IServiceModule
{
    public void AddServices(IServiceCollection services) => services.AddSingleton<IBotEraser, SqliteBotEraser>();
}
