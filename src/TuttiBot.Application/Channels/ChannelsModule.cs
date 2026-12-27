using Microsoft.Extensions.DependencyInjection;

namespace TuttiBot.Application.Channels;

public sealed class ChannelsModule : IServiceModule
{
    public void AddServices(IServiceCollection services)
    {
        services.AddSingleton<WhatsAppState>();
        services.AddSingleton<IInboundWhatsApp, NoInboundWhatsApp>();
    }
}
