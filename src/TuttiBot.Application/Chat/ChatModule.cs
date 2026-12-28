using Microsoft.Extensions.DependencyInjection;

namespace TuttiBot.Application.Chat;

public sealed class ChatModule : IServiceModule
{
    public void AddServices(IServiceCollection services)
    {
        services.AddSingleton<ReceiveMessage>();
        services.AddSingleton<HostVoice>();
        services.AddSingleton<ProgressReport>();
    }
}
