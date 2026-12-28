using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application;
using TuttiBot.Application.Research;

namespace TuttiBot.Infrastructure.Data;

public sealed class SqliteResearchTimeStoreModule : IServiceModule
{
    public void AddServices(IServiceCollection services) => services.AddSingleton<IResearchTimeStore, SqliteResearchTimeStore>();
}
