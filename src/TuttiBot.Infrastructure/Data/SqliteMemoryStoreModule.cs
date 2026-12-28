using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application;
using TuttiBot.Application.Memory;

namespace TuttiBot.Infrastructure.Data;

public sealed class SqliteMemoryStoreModule : IServiceModule
{
    public void AddServices(IServiceCollection services)
    {
        services.AddSingleton<IMemoryStore, SqliteMemoryStore>();
        services.AddSingleton<IMemoryReader, SqliteMemoryReader>();
        services.AddSingleton<IMemoryVectorIndex, SqliteMemoryVectorIndex>();
    }
}
