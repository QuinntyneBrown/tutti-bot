using TuttiBot.Application.Email;
using TuttiBot.Application.Secrets;
using TuttiBot.Host.Features.Setup;

namespace TuttiBot.Host.Features.Channels;

/// <summary>The owner's mail account. No answer holds the password.</summary>
public sealed class EmailSettingsEndpoints : IEndpointModule
{
    public void MapEndpoints(IEndpointRouteBuilder routes)
    {
        routes.MapGet("/api/settings/email", View);
        routes.MapPut("/api/settings/email", (EmailSettingsRequest wanted, EmailAccount account) =>
        {
            try
            {
                account.Save(wanted.Server, wanted.Port, wanted.User, wanted.Password, wanted.OwnerAddress);
                return Results.Ok(View(account));
            }
            catch (SecretStoreUnavailableException unavailable)
            {
                return Refused("Not saved.", unavailable.Message);
            }
        });
        routes.MapPost("/api/settings/email/test", TestAsync);
    }

    private static object View(EmailAccount account)
    {
        var kept = account.Settings;
        return new
        {
            server = kept?.Server, port = kept?.Port, user = kept?.User, ownerAddress = kept?.OwnerAddress, passwordStored = kept is not null,
            passwordStore = TokenStoreName.Here,
        };
    }

    /// <summary>Sends the owner one message in fixed words.</summary>
    private static async Task<IResult> TestAsync(EmailAccount account, CancellationToken cancellation)
    {
        var settings = account.Settings;
        try
        {
            await account.SendAsync(
                new(settings?.OwnerAddress ?? "", "Tutti Bot can send you email", "Your email settings work. Notices will come to this address."),
                cancellation);
            return Results.NoContent();
        }
        catch (MailException failure)
        {
            return Refused(failure.Failure == MailFailure.Unclear ? "It isn’t clear if it was sent." : "Nothing was sent.", failure.Says(settings!.Server));
        }
        catch (SecretStoreUnavailableException unavailable)
        {
            return Refused("Nothing was sent.", unavailable.Message);
        }
    }

    private static IResult Refused(string title, string detail) =>
        Results.Problem(statusCode: StatusCodes.Status503ServiceUnavailable, title: title, detail: detail);
}
