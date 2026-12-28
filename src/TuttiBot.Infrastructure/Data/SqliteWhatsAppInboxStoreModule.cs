using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application;
using TuttiBot.Application.Channels;

namespace TuttiBot.Infrastructure.Data;

public sealed class SqliteWhatsAppInboxStoreModule : IServiceModule
{
    public void AddServices(IServiceCollection services) => services.AddSingleton<IWhatsAppInboxStore, SqliteWhatsAppInboxStore>();
}
