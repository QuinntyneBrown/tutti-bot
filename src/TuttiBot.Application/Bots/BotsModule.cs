using Microsoft.Extensions.DependencyInjection;

namespace TuttiBot.Application.Bots;

public sealed class BotsModule : IServiceModule
{
    public void AddServices(IServiceCollection services)
    {
        services.AddSingleton<BotService>();
        services.AddSingleton<DefaultBot>();
    }
}
