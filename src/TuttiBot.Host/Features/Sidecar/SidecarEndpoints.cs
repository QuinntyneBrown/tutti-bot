using TuttiBot.Application.Channels;
using TuttiBot.Host.Security;
using TuttiBot.Infrastructure.Channels;

namespace TuttiBot.Host.Features.Sidecar;

/// <summary>The sidecar's way in. It has this run's secret and no session, and it is not under <c>/api</c>.</summary>
public sealed class SidecarEndpoints : IEndpointModule
{
    public void MapEndpoints(IEndpointRouteBuilder routes) =>
        routes.MapPost("/sidecar/events", async (HttpRequest request, SidecarSession session, SidecarEventHandler handler) =>
        {
            // The secret is checked before the body is read.
            if (!session.Accepts(request.Headers.Authorization))
            {
                return Results.Unauthorized();
            }

            var sent = JsonBody.Read<SidecarEvent>(await JsonBody.BytesAsync(request));
            return sent is null ? Results.BadRequest() : handler.Handle(sent);
        }).WithMetadata(BodyLimits.Message);
}
