using TuttiBot.Application.Diagnostics;

namespace TuttiBot.Host.Features.Diagnostics;

public sealed class DiagnosticLogEndpoints : IEndpointModule
{
    public static readonly TimeSpan Retention = TimeSpan.FromDays(14);

    public void MapEndpoints(IEndpointRouteBuilder routes)
    {
        routes.MapGet("/api/diagnostics/logs", (int? limit, IDiagnosticLogStore logs) =>
            Results.Ok(logs.Latest(limit ?? 100)));

        routes.MapPost("/api/diagnostics/logs/prune", (IDiagnosticLogStore logs, TimeProvider clock) =>
        {
            var removed = logs.PruneOlderThan(clock.GetUtcNow() - Retention);
            return Results.Ok(new { removed });
        });
    }
}
