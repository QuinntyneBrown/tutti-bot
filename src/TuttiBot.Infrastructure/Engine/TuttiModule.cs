using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application;
using TuttiBot.Application.Engine;
using TuttiBot.Application.Secrets;
using TuttiBot.Application.Settings;

namespace TuttiBot.Infrastructure.Engine;

public sealed class TuttiModule : IServiceModule
{
    public void AddServices(IServiceCollection services) => services.AddSingleton<IEngineClient>(provider => new GatedEngineClient(new TuttiEngineClient(
        new HttpClient(new SocketsHttpHandler { AllowAutoRedirect = false, PooledConnectionLifetime = TimeSpan.FromMinutes(5) })
        {
            Timeout = TimeSpan.FromSeconds(30),
        },
        provider.GetRequiredService<ISettingStore>(),
        provider.GetRequiredService<ISecretStore>()),
        provider.GetRequiredService<EngineGate>()));
}
