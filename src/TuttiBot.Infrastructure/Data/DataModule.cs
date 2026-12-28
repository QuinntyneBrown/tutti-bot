using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application;
using TuttiBot.Application.Actions;
using TuttiBot.Application.Bots;
using TuttiBot.Application.Chat;
using TuttiBot.Application.Engine;
using TuttiBot.Application.Security;
using TuttiBot.Application.Settings;
using TuttiBot.Application.Wake;

namespace TuttiBot.Infrastructure.Data;

public sealed class DataModule : IServiceModule
{
    public void AddServices(IServiceCollection services)
    {
        services.AddSingleton<Database>();
        services.AddSingleton<MigrationRunner>(provider => new MigrationRunner(provider.GetRequiredService<Database>()));
        services.AddSingleton<IBotStore, SqliteBotStore>();
        services.AddSingleton<IChatStore, SqliteChatStore>();
        services.AddSingleton<IWakeStore, SqliteWakeStore>();
        services.AddSingleton<IActionStore, SqliteActionStore>();
        services.AddSingleton<IActionLog, SqliteActionLog>();
        services.AddSingleton<IActionLogReader, SqliteActionLogReader>();
        services.AddSingleton<IPolicyStore, SqlitePolicyStore>();
        services.AddSingleton<IPolicyWriter, SqlitePolicyWriter>();
        services.AddSingleton<IEngineRequestStore, SqliteEngineRequestStore>();
        services.AddSingleton<ISettingStore, SqliteSettingStore>();
        services.AddSingleton<ISessionStore, SqliteSessionStore>();
    }
}
