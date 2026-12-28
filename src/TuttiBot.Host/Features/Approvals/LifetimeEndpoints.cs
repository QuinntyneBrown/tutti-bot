using TuttiBot.Application.Actions;

namespace TuttiBot.Host.Features.Approvals;

public sealed class LifetimeEndpoints : IEndpointModule
{
    public void MapEndpoints(IEndpointRouteBuilder routes)
    {
        routes.MapGet("/api/settings/approval-lifetime", (ApprovalLifetime lifetime) => new LifetimeHours(lifetime.Hours));
        routes.MapPut("/api/settings/approval-lifetime", (LifetimeHours wanted, ApprovalLifetime lifetime) =>
        {
            lifetime.Set(wanted.Hours);
            return new LifetimeHours(lifetime.Hours);
        });
    }
}
