using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application.Actions;

namespace TuttiBot.Application.Email;

public sealed class EmailModule : IServiceModule
{
    public void AddServices(IServiceCollection services)
    {
        services.AddSingleton<EmailAccount>();
        services.AddSingleton<IActionKind, EmailSendKind>();
        services.AddSingleton<IActionHandler, EmailSendHandler>();
    }
}
