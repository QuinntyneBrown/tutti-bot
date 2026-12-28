using System.Text.Json;
using TuttiBot.Application.Engine;
using TuttiBot.Application.Secrets;
using TuttiBot.Host.Security;

namespace TuttiBot.Host.Features.Callbacks;

/// <summary>Tutti's way in when a job ends. It has a signature and no session, and it is not under <c>/api</c>.</summary>
public sealed class CallbackEndpoints : IEndpointModule
{
    public const string Path = "/callbacks/tutti";

    public void MapEndpoints(IEndpointRouteBuilder routes) =>
        routes.MapPost(Path + "/{requestId:guid}",
            async (Guid requestId, HttpContext context, CallbackSecret secret, CallbackReceiver receiver, TimeProvider clock) =>
            {
                var raw = await JsonBody.BytesAsync(context.Request);
                string signedWith;
                try
                {
                    signedWith = secret.For(requestId);
                }
                catch (SecretStoreUnavailableException)
                {
                    return Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
                }

                if (!TuttiSignature.Fits(context.Request.Headers["Tutti-Signature"], raw, signedWith, clock.GetUtcNow()))
                {
                    return Results.Unauthorized();
                }

                if (!Guid.TryParse(context.Request.Headers["Tutti-Delivery"], out var delivery))
                {
                    return Results.BadRequest();
                }

                await receiver.ReceiveAsync(requestId, delivery, JsonBody.Read<JsonElement>(raw), context.RequestAborted);
                return Results.Ok();
            }).WithMetadata(BodyLimits.Callback);
}
