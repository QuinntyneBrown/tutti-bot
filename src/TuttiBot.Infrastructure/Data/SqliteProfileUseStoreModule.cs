using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application;
using TuttiBot.Application.Status;

namespace TuttiBot.Infrastructure.Data;

public sealed class SqliteProfileUseStoreModule : IServiceModule
{
    public void AddServices(IServiceCollection services) => services.AddSingleton<IProfileUseStore, SqliteProfileUseStore>();
}
