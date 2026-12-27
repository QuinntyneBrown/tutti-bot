using System.Runtime.InteropServices;
using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application;
using TuttiBot.Application.Secrets;

namespace TuttiBot.Infrastructure.Secrets;

public sealed class SecretsModule : IServiceModule
{
    public void AddServices(IServiceCollection services) => Add(services, RuntimeInformation.IsOSPlatform);

    public static void Add(IServiceCollection services, Func<OSPlatform, bool> runsOn)
    {
#pragma warning disable CA1416 // Only constructors run.
        if (runsOn(OSPlatform.OSX))
        {
            services.AddSingleton<ISecretStore>(new KeychainStore());
        }
        else if (runsOn(OSPlatform.Windows))
        {
            services.AddSingleton<ISecretStore>(new CredentialManagerStore(new NativeCredentialApi()));
        }
#pragma warning restore CA1416
    }
}
