using TuttiBot.Application.Actions;
using TuttiBot.Application.Bots;
using TuttiBot.Domain.Actions;

namespace TuttiBot.Host.Features.Approvals;

public sealed class ApprovalEndpoints : IEndpointModule
{
    /// <summary>Long enough to see after a week away; the action log keeps them all (ADR 0024).</summary>
    private static readonly TimeSpan ShownClosed = TimeSpan.FromDays(7);

    public void MapEndpoints(IEndpointRouteBuilder routes)
    {
        routes.MapGet("/api/approvals", (IApprovalStore approvals, UnclearActions unclear, IBotStore bots, TimeProvider clock) =>
        {
            var since = clock.GetUtcNow() - ShownClosed;
            return approvals.Pending().Select(request => View(request, bots))
                .Concat(unclear.Since(since).Select(ended => View(ended.Request, bots) with { UnclearAt = ended.At }))
                .Concat(approvals.Expired(since).Select(request => View(request, bots)));
        });
        routes.MapGet("/api/approvals/{id:guid}", (Guid id, IApprovalStore approvals, IBotStore bots) =>
            approvals.Find(id) is { } request ? Results.Ok(View(request, bots)) : Results.NotFound());
        routes.MapPost("/api/approvals/{id:guid}/approve", (Guid id, Approval answer, ApprovalService service, IBotStore bots) =>
            Answer(service.Approve(id, answer.Digest ?? ""), bots));
        routes.MapPost("/api/approvals/{id:guid}/decline", (Guid id, ApprovalService service, IBotStore bots) =>
            Answer(service.Decline(id), bots));
    }

    /// <summary>409 carries the request the owner should look at now.</summary>
    private static IResult Answer(ApprovalAnswer? answer, IBotStore bots) => answer switch
    {
        null => Results.NotFound(),
        { Accepted: true } => Results.Ok(View(answer.Request, bots)),
        _ => Results.Problem(
            answer.Request.State switch
            {
                ApprovalState.Pending => "The content changed after it was shown.",
                ApprovalState.Expired => "This request expired, so nothing was done.",
                _ => "This request is closed.",
            },
            statusCode: StatusCodes.Status409Conflict,
            extensions: new Dictionary<string, object?> { ["request"] = View(answer.Request, bots) }),
    };

    private static ApprovalView View(ApprovalRequest request, IBotStore bots) =>
        ApprovalView.Of(request, bots.Find(request.BotId)?.Name ?? "");
}
