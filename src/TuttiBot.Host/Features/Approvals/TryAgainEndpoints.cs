using TuttiBot.Application.Actions;
using TuttiBot.Application.Bots;

namespace TuttiBot.Host.Features.Approvals;

public sealed class TryAgainEndpoints : IEndpointModule
{
    /// <summary>Sends nothing: the answer is the new request, which needs its own approval.</summary>
    public void MapEndpoints(IEndpointRouteBuilder routes) =>
        routes.MapPost("/api/actions/{id:guid}/retry", (Guid id, UnclearActions unclear, IBotStore bots) =>
            unclear.TryAgain(id) is { } request
                ? Results.Ok(ApprovalView.Of(request, bots.Find(request.BotId)?.Name ?? ""))
                : Results.NotFound());
}
