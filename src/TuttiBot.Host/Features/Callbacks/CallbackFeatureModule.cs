using TuttiBot.Application;
using TuttiBot.Application.Engine;

namespace TuttiBot.Host.Features.Callbacks;

public sealed class CallbackFeatureModule : IServiceModule
{
    public void AddServices(IServiceCollection services) => services.AddSingleton<ICallbackAddress, CallbackAddress>();
}
