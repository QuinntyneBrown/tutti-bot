using TuttiBot.Application.Actions;
using TuttiBot.Application.Bots;

namespace TuttiBot.Host.Features.Approvals;

public sealed class ApprovalCountEndpoints : IEndpointModule
{
    public void MapEndpoints(IEndpointRouteBuilder routes) =>
        routes.MapGet("/api/approvals/count", (IApprovalStore approvals, IBotStore bots) =>
        {
            var pending = approvals.Pending();
            var newest = pending.Count == 0
                ? null
                : ApprovalView.Of(pending[0], bots.Find(pending[0].BotId)?.Name ?? "");
            return new ApprovalCount(pending.Count, newest);
        });
}
