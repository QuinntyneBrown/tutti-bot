using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application;
using TuttiBot.Application.Changes;

namespace TuttiBot.Infrastructure.Data;

public sealed class SqliteEndedJobStoreModule : IServiceModule
{
    public void AddServices(IServiceCollection services) => services.AddSingleton<IEndedJobStore, SqliteEndedJobStore>();
}
