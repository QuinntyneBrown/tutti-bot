using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application;
using TuttiBot.Application.Meetings;

namespace TuttiBot.Infrastructure.Data;

public sealed class SqliteMeetingStoreModule : IServiceModule
{
    public void AddServices(IServiceCollection services) => services.AddSingleton<IMeetingStore, SqliteMeetingStore>();
}
