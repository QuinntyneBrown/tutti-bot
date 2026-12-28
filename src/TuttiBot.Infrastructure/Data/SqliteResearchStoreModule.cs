using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application;
using TuttiBot.Application.Research;

namespace TuttiBot.Infrastructure.Data;

public sealed class SqliteResearchStoreModule : IServiceModule
{
    public void AddServices(IServiceCollection services) => services.AddSingleton<IResearchStore, SqliteResearchStore>();
}
