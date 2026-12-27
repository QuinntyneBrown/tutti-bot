using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application;
using TuttiBot.Application.Channels;

namespace TuttiBot.Infrastructure.Channels;

public sealed class SidecarModule : IServiceModule
{
    public void AddServices(IServiceCollection services)
    {
        services.AddSingleton<SidecarSession>();
        services.AddSingleton<IWhatsAppSidecar>(provider => new HttpWhatsAppSidecar(
            new HttpClient(new SocketsHttpHandler { AllowAutoRedirect = false, UseProxy = false })
            {
                Timeout = TimeSpan.FromSeconds(30),
            },
            provider.GetRequiredService<SidecarSession>()));
    }
}
