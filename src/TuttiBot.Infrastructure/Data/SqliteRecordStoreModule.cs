using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application;
using TuttiBot.Application.Records;

namespace TuttiBot.Infrastructure.Data;

public sealed class SqliteRecordStoreModule : IServiceModule
{
    public void AddServices(IServiceCollection services) => services.AddSingleton<IRecordStore, SqliteRecordStore>();
}
