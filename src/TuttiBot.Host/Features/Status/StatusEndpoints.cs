using TuttiBot.Application.Status;

namespace TuttiBot.Host.Features.Status;

public sealed class StatusEndpoints : IEndpointModule
{
    public void MapEndpoints(IEndpointRouteBuilder routes) =>
        routes.MapGet("/api/status", (IEnumerable<IStatusSource> sources) =>
            sources.SelectMany(source => source.Read()).OrderByDescending(condition => condition.Tone));
}
