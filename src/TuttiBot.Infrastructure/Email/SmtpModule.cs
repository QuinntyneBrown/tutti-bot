using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application;
using TuttiBot.Application.Email;

namespace TuttiBot.Infrastructure.Email;

public sealed class SmtpModule : IServiceModule
{
    public void AddServices(IServiceCollection services)
    {
        services.AddSingleton<MailRoots>();
        services.AddSingleton<IMailSender, SmtpMailSender>();
    }
}
