using TuttiBot.Application.Engine;

namespace TuttiBot.Host.Features.Setup;

/// <summary>What leaves the computer, and that the owner knows it (L2-053).</summary>
public sealed class AcknowledgementEndpoints : IEndpointModule
{
    public void MapEndpoints(IEndpointRouteBuilder routes)
    {
        routes.MapGet("/api/settings/data", (DataConsent consent) => new { acknowledged = consent.Given });
        routes.MapPost("/api/settings/data/acknowledgement", (DataConsent consent) =>
        {
            consent.Give();
            return Results.NoContent();
        });
    }
}
