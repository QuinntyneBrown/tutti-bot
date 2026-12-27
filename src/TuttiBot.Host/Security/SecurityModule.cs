using TuttiBot.Application;

namespace TuttiBot.Host.Security;

public sealed class SecurityModule : IServiceModule
{
    public void AddServices(IServiceCollection services)
    {
        services.AddSingleton<HostAddress>();
        services.AddSingleton<SignInLinks>();
        services.AddSingleton<Sessions>();
        services.AddHostedService<SignInPipe>();
    }
}
