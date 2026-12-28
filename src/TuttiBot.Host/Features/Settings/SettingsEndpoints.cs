using TuttiBot.Application.Engine;
using TuttiBot.Application.Status;
using TuttiBot.Host.Features.Setup;

namespace TuttiBot.Host.Features.Settings;

public sealed class SettingsEndpoints : IEndpointModule
{
    public void MapEndpoints(IEndpointRouteBuilder routes) =>
        routes.MapGet("/api/settings", (EngineConnection connection, EngineStatus status, DataConsent consent) => new
        {
            engine = new
            {
                address = connection.Address,
                clientName = connection.ClientName,
                state = status.State,
                tokenStore = TokenStoreName.Here,
            },
            dataAcknowledgedAt = consent.GivenAt,
            instructions = ProfileInstructions.All,
        });
}
