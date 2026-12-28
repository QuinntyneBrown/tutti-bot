using Microsoft.Extensions.DependencyInjection;

namespace TuttiBot.Application.Email;

public sealed class EmailModule : IServiceModule
{
    public void AddServices(IServiceCollection services) => services.AddSingleton<EmailAccount>();
}
