using TuttiBot.Application;

namespace TuttiBot.Host.Background;

public sealed class EmbeddingLoaderModule : IServiceModule
{
    public void AddServices(IServiceCollection services)
    {
        services.AddHostedService<EmbeddingLoader>();
        services.AddHostedService<DeferredIndexingService>();
    }
}
