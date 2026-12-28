using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application;
using TuttiBot.Application.Changes;

namespace TuttiBot.Infrastructure.Data;

public sealed class SqliteSeenFileStoreModule : IServiceModule
{
    public void AddServices(IServiceCollection services) => services.AddSingleton<ISeenFileStore, SqliteSeenFileStore>();
}
