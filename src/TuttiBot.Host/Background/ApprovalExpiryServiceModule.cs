using TuttiBot.Application;
using TuttiBot.Application.Actions;

namespace TuttiBot.Host.Background;

public sealed class ApprovalExpiryServiceModule : IServiceModule
{
    public void AddServices(IServiceCollection services)
    {
        services.AddSingleton<ApprovalExpiry>();
        services.AddHostedService<ApprovalExpiryService>();
    }
}
