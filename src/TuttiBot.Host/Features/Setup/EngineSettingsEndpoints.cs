using TuttiBot.Application.Engine;
using TuttiBot.Application.Secrets;

namespace TuttiBot.Host.Features.Setup;

/// <summary>The connection to Tutti. No answer holds the token.</summary>
public sealed class EngineSettingsEndpoints : IEndpointModule
{
    public void MapEndpoints(IEndpointRouteBuilder routes)
    {
        routes.MapGet("/api/settings/engine", (EngineConnection connection) =>
            new { address = connection.Address, clientName = connection.ClientName, tokenStore = TokenStoreName.Here });
        routes.MapPost("/api/settings/engine", ConnectAsync);
    }

    private static async Task<IResult> ConnectAsync(
        EngineSettings request, EngineConnection connection, CancellationToken cancellation)
    {
        try
        {
            var client = await connection.ConnectAsync(request.Address ?? "", request.Token, cancellation);
            return Results.Ok(new { address = connection.Address, clientName = client.Name });
        }
        catch (EngineUnavailableException failure) when (failure.State == EngineState.TokenRejected)
        {
            return Results.ValidationProblem(new Dictionary<string, string[]>
            {
                ["token"] = ["Tutti rejected this token (401). Create a new one."],
            });
        }
        catch (EngineUnavailableException failure) when (failure.State == EngineState.CertificateNotTrusted)
        {
            return Refused(
                "This computer doesn’t trust Tutti’s certificate.",
                "Trust it as Tutti’s setup describes. Certificate checks can’t be turned off.");
        }
        catch (EngineUnavailableException failure) when (failure.RetryAfter is { } wait)
        {
            return Refused("Tutti is busy.", $"It asks to wait {Math.Ceiling(wait.TotalSeconds):0} s. Then try again.");
        }
        catch (EngineUnavailableException)
        {
            return Refused("Tutti didn’t answer.", "Check that Tutti is running, then try again.");
        }
        catch (SecretStoreUnavailableException unavailable)
        {
            return Refused("The token wasn’t stored.", unavailable.Message);
        }
    }

    private static IResult Refused(string title, string detail) =>
        Results.Problem(statusCode: StatusCodes.Status503ServiceUnavailable, title: title, detail: detail);
}
