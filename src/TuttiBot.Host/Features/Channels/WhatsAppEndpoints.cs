using TuttiBot.Application.Channels;

namespace TuttiBot.Host.Features.Channels;

/// <summary>The WhatsApp link as the owner sets it up.</summary>
public sealed class WhatsAppEndpoints : IEndpointModule
{
    public void MapEndpoints(IEndpointRouteBuilder routes)
    {
        routes.MapGet("/api/whatsapp", View);
        routes.MapPut("/api/settings/whatsapp", (OwnerNumberRequest wanted, OwnerNumber owner, WhatsAppState state, TimeProvider clock) =>
        {
            owner.Save(wanted.OwnerNumber);
            return View(owner, state, clock);
        });
        routes.MapPost("/api/whatsapp/pair", (WhatsAppPairing pairing, CancellationToken cancellation) =>
            DoneAsync(pairing.StartAsync(cancellation)));
        routes.MapPost("/api/whatsapp/unpair", (WhatsAppPairing pairing, CancellationToken cancellation) =>
            DoneAsync(pairing.CancelAsync(cancellation)));
    }

    private static object View(OwnerNumber owner, WhatsAppState state, TimeProvider clock) => new
    {
        ownerNumber = owner.Value,
        state = state.State,
        linked = state.Linked,
        code = state.PairingCode?.Code,
        ended = state.Ended,
        restartsInSeconds = state.RestartsAt is { } at ? Math.Max(1, (int)Math.Ceiling((at - clock.GetUtcNow()).TotalSeconds)) : (int?)null,
    };

    private static async Task<IResult> DoneAsync(Task asked)
    {
        try
        {
            await asked;
            return Results.NoContent();
        }
        catch (SidecarUnavailableException unavailable)
        {
            return Results.Problem(
                statusCode: StatusCodes.Status503ServiceUnavailable, title: "Nothing was linked.", detail: unavailable.Message);
        }
    }
}
