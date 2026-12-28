using TuttiBot.Application.Bots;
using TuttiBot.Application.Chat;
using TuttiBot.Domain.Bots;
using TuttiBot.Domain.Chat;

namespace TuttiBot.Application.Channels;

/// <summary>
/// Gives the owner's message to the bot it names (L2-047). What anyone else writes is counted and dropped, and never logged.
/// </summary>
public sealed class WhatsAppInbound(
    OwnerNumber owner, IWhatsAppInboxStore inbox, IBotStore bots, DefaultBot defaultBot, ReceiveMessage receive,
    WhatsAppDecisions decisions) : IInboundWhatsApp
{
    public bool TryAccept(SidecarEvent message)
    {
        if (inbox.Knows(message.Id!))
        {
            return true;
        }

        // With the owner's own account linked, only their chat with themselves is meant for a bot.
        if (message.Group || message.From != owner.Value || message.Chat != owner.Value)
        {
            // What the linked account writes to others came from no other number.
            if (!message.FromMe)
            {
                inbox.Drop(message.Id!);
            }

            return true;
        }

        if (string.IsNullOrWhiteSpace(message.Text))
        {
            return true;
        }

        if (decisions.Handle(message.Id!, message.Text))
        {
            return true;
        }

        if (Address(message.Text) is not { } to)
        {
            return false;
        }

        receive.Handle(to.Bot, to.Text, MessageChannel.WhatsApp, message.Id);
        return true;
    }

    /// <summary>"Name: text" is for that bot, and anything else as it stands for the default bot. Null while there is no bot.</summary>
    private (Bot Bot, string Text)? Address(string text)
    {
        var colon = text.IndexOf(':', StringComparison.Ordinal);
        while (colon >= 0)
        {
            // A name may hold a colon itself.
            var name = text[..colon].Trim();
            if (bots.List().FirstOrDefault(bot => string.Equals(bot.Name, name, StringComparison.OrdinalIgnoreCase)) is { } named)
            {
                var rest = text[(colon + 1)..].Trim();
                return (named, rest.Length == 0 ? text : rest);
            }

            colon = colon < Bot.NameLength ? text.IndexOf(':', colon + 1) : -1;
        }

        return defaultBot.Find() is { } bot ? (bot, text) : null;
    }
}
