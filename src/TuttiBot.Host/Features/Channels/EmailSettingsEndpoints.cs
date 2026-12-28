using TuttiBot.Application.Email;
using TuttiBot.Application.Secrets;
using TuttiBot.Application.Settings;
using TuttiBot.Domain;
using TuttiBot.Host.Features.Setup;

namespace TuttiBot.Host.Features.Channels;

/// <summary>The owner's mail account. No answer holds the password.</summary>
public sealed class EmailSettingsEndpoints : IEndpointModule
{
    public void MapEndpoints(IEndpointRouteBuilder routes)
    {
        routes.MapGet("/api/settings/email", View);
        routes.MapPut("/api/settings/email", (EmailSettingsRequest wanted, EmailAccount account, ISettingStore store) =>
        {
            try
            {
                if (wanted.Notices is not (null or "ui" or "email" or "whatsapp"))
                {
                    throw new DomainException("notices", "Select a notice channel.");
                }

                if (wanted.Notices is "email" or null || account.Settings is not null
                    || !string.IsNullOrWhiteSpace(wanted.Server) || !string.IsNullOrWhiteSpace(wanted.User)
                    || !string.IsNullOrEmpty(wanted.Password) || !string.IsNullOrWhiteSpace(wanted.OwnerAddress))
                {
                    account.Save(wanted.Server, wanted.Port, wanted.User, wanted.Password, wanted.OwnerAddress);
                }

                if (wanted.Notices is not null)
                {
                    store.Set(SettingKeys.Notices, wanted.Notices);
                }

                return Results.Ok(View(account, store));
            }
            catch (SecretStoreUnavailableException unavailable)
            {
                return Refused("Not saved.", unavailable.Message);
            }
        });
        routes.MapPost("/api/settings/email/test", TestAsync);
    }

    private static object View(EmailAccount account, ISettingStore store)
    {
        var kept = account.Settings;
        return new
        {
            server = kept?.Server, port = kept?.Port, user = kept?.User, ownerAddress = kept?.OwnerAddress, passwordStored = kept is not null,
            notices = store.Get(SettingKeys.Notices) ?? "ui",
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
