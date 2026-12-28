using System.Text.Json;
using Microsoft.AspNetCore.Http.Features;
using TuttiBot.Application.Engine;
using TuttiBot.Application.Secrets;

namespace TuttiBot.Host.Features.Callbacks;

/// <summary>Tutti's way in when a job ends. It has a signature and no session, and it is not under <c>/api</c>.</summary>
public sealed class CallbackEndpoints : IEndpointModule
{
    public const string Path = "/callbacks/tutti";

    /// <summary>An output holds up to 256 KiB.</summary>
    private const int LargestBody = 320 * 1024;

    public void MapEndpoints(IEndpointRouteBuilder routes) =>
        routes.MapPost(Path + "/{requestId:guid}",
            async (Guid requestId, HttpContext context, CallbackSecret secret, CallbackReceiver receiver, TimeProvider clock) =>
            {
                context.Features.GetRequiredFeature<IHttpMaxRequestBodySizeFeature>().MaxRequestBodySize = LargestBody;
                using var raw = new MemoryStream();
                await context.Request.Body.CopyToAsync(raw, context.RequestAborted);
                string signedWith;
                try
                {
                    signedWith = secret.For(requestId);
                }
                catch (SecretStoreUnavailableException)
                {
                    return Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
                }

                if (!TuttiSignature.Fits(context.Request.Headers["Tutti-Signature"], raw.ToArray(), signedWith, clock.GetUtcNow()))
                {
                    return Results.Unauthorized();
                }

                if (!Guid.TryParse(context.Request.Headers["Tutti-Delivery"], out var delivery))
                {
                    return Results.BadRequest();
                }

                using var body = JsonDocument.Parse(raw.ToArray());
                await receiver.ReceiveAsync(requestId, delivery, body.RootElement, context.RequestAborted);
                return Results.Ok();
            });
}
