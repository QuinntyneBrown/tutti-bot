using Microsoft.Extensions.DependencyInjection;

namespace TuttiBot.Application.Channels;

public sealed class ChannelsModule : IServiceModule
{
    public void AddServices(IServiceCollection services)
    {
        services.AddSingleton<WhatsAppState>();
        services.AddSingleton<WhatsAppDecisions>();
        services.AddSingleton<Status.IStatusSource>(provider => provider.GetRequiredService<WhatsAppDecisions>());
        services.AddSingleton<OwnerNumber>();
        services.AddSingleton<WhatsAppPairing>();
        services.AddSingleton<ChannelRouter>();
        services.AddSingleton<SystemNotices>();
        services.AddSingleton<IDeliveryChannel, WhatsAppChannel>();
        services.AddSingleton<IInboundWhatsApp, WhatsAppInbound>();
    }
}
