using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application;
using TuttiBot.Application.Actions;

namespace TuttiBot.Infrastructure.Data;

public sealed class SqliteOutsideAttemptStoreModule : IServiceModule
{
    public void AddServices(IServiceCollection services) => services.AddSingleton<IOutsideAttemptStore, SqliteOutsideAttemptStore>();
}
