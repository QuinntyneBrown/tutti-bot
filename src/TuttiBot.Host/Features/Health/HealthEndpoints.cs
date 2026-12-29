using TuttiBot.Application.Bots;
using TuttiBot.Application.Channels;
using TuttiBot.Application.Engine;
using TuttiBot.Application.Memory;
using TuttiBot.Application.Research;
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
            DeferredIndexer indexer,
            ContainmentRecord containment,
            IBotStore bots,
            CallBudget budget,
            TimeProvider clock) =>
        {
            var now = clock.GetUtcNow();
            var allBots = bots.List();
            var usedToday = allBots.Sum(bot => budget.UsedToday(bot.Id).Used);
            var dailyCap = allBots.Sum(bot => bot.Limits.DailyCalls);
            var lastCheck = containment.Last;
            return Results.Ok(new
            {
                database = new { schema = migrations.CurrentVersion, checkedAt = now },
                engine = new { state = engine.State, checkedAt = engine.CheckedAt },
                whatsapp = new { state = whatsApp.State, checkedAt = now },
                embedding = new { available = embedding.Available, problem = embedding.Problem, pendingCount = indexer.PendingCount(), checkedAt = now },
                profiles = new
                {
                    thinkProfile = "tutti-bot-think",
                    researchProfile = "tutti-bot-research",
                    containmentPassed = containment.Passed,
                    checkedCli = lastCheck?.Cli,
                    checkedAt = lastCheck?.On,
                },
                limits = new
                {
                    botCount = allBots.Count,
                    callsUsedToday = usedToday,
                    dailyCallCap = dailyCap,
                    checkedAt = now,
                },
            });
        });
}
