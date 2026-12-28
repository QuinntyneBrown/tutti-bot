using TuttiBot.Application;

namespace TuttiBot.Host.Features.Jobs;

public sealed class JobFeatureModule : IServiceModule
{
    public void AddServices(IServiceCollection services) => services.AddSingleton<JobViews>();
}
