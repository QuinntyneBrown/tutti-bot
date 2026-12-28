using TuttiBot.Application.Memory;

namespace TuttiBot.Host.Background;

/// <summary>Loads the memory model beside the start, which takes about a second.</summary>
public sealed class EmbeddingLoader(IEmbeddingModel model) : BackgroundService
{
    protected override Task ExecuteAsync(CancellationToken stoppingToken) => Task.Run(model.TryLoad, stoppingToken);
}
