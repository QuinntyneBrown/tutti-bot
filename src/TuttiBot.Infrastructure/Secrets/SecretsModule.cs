using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application;
using TuttiBot.Application.Secrets;

namespace TuttiBot.Infrastructure.Secrets;

public sealed class SecretsModule : IServiceModule
{
    public void AddServices(IServiceCollection services)
    {
        if (OperatingSystem.IsMacOS())
        {
            services.AddSingleton<ISecretStore>(new KeychainStore());
        }
    }
}
