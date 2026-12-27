using TuttiBot.Application;

namespace TuttiBot.Host.Features.Sidecar;

public sealed class SidecarFeatureModule : IServiceModule
{
    public void AddServices(IServiceCollection services) => services.AddSingleton<SidecarEventHandler>();
}
