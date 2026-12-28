using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application.Actions;
using TuttiBot.Application.Channels;

namespace TuttiBot.Application.Email;

public sealed class EmailModule : IServiceModule
{
    public void AddServices(IServiceCollection services)
    {
        services.AddSingleton<EmailAccount>();
        services.AddSingleton<IDeliveryChannel, EmailChannel>();
        services.AddSingleton<IActionKind, EmailSendKind>();
        services.AddSingleton<IActionHandler, EmailSendHandler>();
    }
}
