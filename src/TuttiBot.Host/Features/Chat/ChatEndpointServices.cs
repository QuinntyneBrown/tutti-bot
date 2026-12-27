using TuttiBot.Application;

namespace TuttiBot.Host.Features.Chat;

public sealed class ChatEndpointServices : IServiceModule
{
    public void AddServices(IServiceCollection services) => services.AddSingleton<ReplyStatus>();
}
