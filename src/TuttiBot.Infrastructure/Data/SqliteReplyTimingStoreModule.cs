using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application;
using TuttiBot.Application.Chat;

namespace TuttiBot.Infrastructure.Data;

public sealed class SqliteReplyTimingStoreModule : IServiceModule
{
    public void AddServices(IServiceCollection services) =>
        services.AddSingleton<IReplyTimingStore, SqliteReplyTimingStore>();
}
