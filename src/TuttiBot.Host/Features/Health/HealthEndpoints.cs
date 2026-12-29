using TuttiBot.Application.Channels;
using TuttiBot.Application.Engine;
using TuttiBot.Application.Memory;
using TuttiBot.Infrastructure.Data;

namespace TuttiBot.Host.Features.Health;

public sealed class HealthEndpoints : IEndpointModule
{
    public void MapEndpoints(IEndpointRouteBuilder routes) =>
        routes.MapGet("/api/health", (
            MigrationRunner migrations,
            EngineStatus engine,
            WhatsAppState whatsApp,
            IEmbeddingModel embedding,
            DeferredIndexer indexer) => Results.Ok(new
        {
            database = new { schema = migrations.CurrentVersion },
            engine = new { state = engine.State, checkedAt = engine.CheckedAt },
            whatsapp = new { state = whatsApp.State },
            embedding = new { available = embedding.Available, problem = embedding.Problem, pendingCount = indexer.PendingCount() },
        }));
}
