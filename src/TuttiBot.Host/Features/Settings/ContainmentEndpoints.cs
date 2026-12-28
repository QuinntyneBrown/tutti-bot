using TuttiBot.Application.Research;

namespace TuttiBot.Host.Features.Settings;

public sealed class ContainmentEndpoints : IEndpointModule
{
    public void MapEndpoints(IEndpointRouteBuilder routes) =>
        routes.MapPost("/api/settings/containment", (ContainmentPassed found, ContainmentRecord record) =>
        {
            record.Pass(found.Cli, found is { ShellFails: true, FilesFail: true, ToolsUnavailable: true, OutputWritten: true });
            return Results.NoContent();
        });
}
