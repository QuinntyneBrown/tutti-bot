using TuttiBot.Application.Memory;

namespace TuttiBot.Host.Background;

/// <summary>Catches up deferred memory embeddings once the local model is available (L2-064).</summary>
public sealed class DeferredIndexingService(DeferredIndexer indexer, IEmbeddingModel model) : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromSeconds(15);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                if (model.Available || model.TryLoad())
                {
                    indexer.IndexPending();
                }
            }
            catch
            {
                // Retried on the next pass; messages stay saved.
            }

            try
            {
                await Task.Delay(Interval, stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }
    }
}
