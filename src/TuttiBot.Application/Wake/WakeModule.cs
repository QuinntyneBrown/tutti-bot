using Microsoft.Extensions.DependencyInjection;

namespace TuttiBot.Application.Wake;

public sealed class WakeModule : IServiceModule
{
    public void AddServices(IServiceCollection services)
    {
        services.AddSingleton<WakeQueue>();
        services.AddSingleton<WakeUpHandler>();
    }
}
