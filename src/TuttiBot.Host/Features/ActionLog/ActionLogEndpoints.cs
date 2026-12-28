using TuttiBot.Application.Actions;

namespace TuttiBot.Host.Features.ActionLog;

/// <summary>Only reads: nothing changes or deletes an entry (L2-040).</summary>
public sealed class ActionLogEndpoints : IEndpointModule
{
    public void MapEndpoints(IEndpointRouteBuilder routes) => routes.MapGet(
        "/api/log",
        (Guid? bot, string? kind, string? outcome, int? page, IActionLogReader log, ActionKindRegistry kinds) =>
        {
            var found = log.Page(new(bot, kind, outcome), page ?? 1);
            return new ActionLogView([.. found.Items.Select(entry => ActionLogRow.Of(entry, kinds))], found.Page, found.Total);
        });
}
