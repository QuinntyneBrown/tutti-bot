using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application.Engine;
using TuttiBot.Application.Status;
using TuttiBot.Application.Think;

namespace TuttiBot.Application.Memory;

public sealed class MemoryModule : IServiceModule
{
    public void AddServices(IServiceCollection services)
    {
        services.AddSingleton<ExtractionService>();
        services.AddSingleton<IJobResultHandler, ExtractionResultHandler>();
        services.AddSingleton<MemoryService>();
        services.AddSingleton<DeferredIndexer>();
        services.AddSingleton<IStatusSource, EmbeddingStatusSource>();
        services.AddSingleton<SimilarityFloor>();
        services.AddSingleton<RecallService>();
        services.AddSingleton<IPromptSection, RecallSection>();
        services.AddSingleton<ComparisonService>();
        services.AddSingleton<IJobResultHandler, ComparisonApplier>();
    }
}
