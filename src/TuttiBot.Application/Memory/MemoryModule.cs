using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application.Engine;

namespace TuttiBot.Application.Memory;

public sealed class MemoryModule : IServiceModule
{
    public void AddServices(IServiceCollection services)
    {
        services.AddSingleton<ExtractionService>();
        services.AddSingleton<IJobResultHandler, ExtractionResultHandler>();
        services.AddSingleton<SimilarityFloor>();
        services.AddSingleton<ComparisonService>();
        services.AddSingleton<IJobResultHandler, ComparisonApplier>();
    }
}
