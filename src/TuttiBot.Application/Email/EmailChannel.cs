using System.Globalization;
using TuttiBot.Application.Actions;
using TuttiBot.Application.Channels;
using TuttiBot.Application.Secrets;

namespace TuttiBot.Application.Email;

/// <summary>Notices to the owner's own address. An answer by email is not read.</summary>
public sealed class EmailChannel(EmailAccount account, TimeProvider clock) : IDeliveryChannel
{
    public NoticeChannel Channel => NoticeChannel.Email;

    public async Task<DeliveryState> SendAsync(Delivery delivery, CancellationToken cancellation)
    {
        if (account.Settings is not { } settings)
        {
            return DeliveryState.Failed;
        }

        try
        {
            await account.SendAsync(Mail(settings.OwnerAddress, delivery), cancellation);
            return DeliveryState.Sent;
        }
        catch (MailException failure)
        {
            return failure.Failure == MailFailure.Unclear ? DeliveryState.Unclear : DeliveryState.Failed;
        }
        catch (SecretStoreUnavailableException)
        {
            return DeliveryState.Failed;
        }
    }

    private MailMessage Mail(string to, Delivery delivery) => delivery.Request is { } request
        ? new(to, $"{delivery.BotName} needs your approval",
            $"“{ActionTitle.Of(request.Kind, request.Values)}” expires {Time(delivery.ExpiresAt!.Value)}. Decide in the Tutti Bot app on your computer.")
        : new(to, $"A message from {delivery.BotName}", $"{delivery.Text}\n\nOpen Tutti Bot on your computer to answer.");

    private string Time(DateTimeOffset at) =>
        TimeZoneInfo.ConvertTime(at, clock.LocalTimeZone).ToString("d MMMM 'at' HH:mm", CultureInfo.InvariantCulture);
}
