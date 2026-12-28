using TuttiBot.Application.Bots;
using TuttiBot.Application.Chat;
using TuttiBot.Application.Wake;
using TuttiBot.Domain.Actions;
using TuttiBot.Domain.Chat;
using TuttiBot.Domain.Wake;

namespace TuttiBot.Application.Records;

/// <summary>Where a record that a bot writes came from, as the host knows it and not as the bot claims it.</summary>
public sealed class RecordSource(IWakeStore wakes, IChatStore chat)
{
    public const int Length = 500;

    /// <param name="claimed">The address the bot names. It is taken only if what woke the bot holds it.</param>
    public string Of(BotAction action, string? claimed)
    {
        var wakeUp = wakes.Find(action.WakeUpId);
        if (claimed is not null && wakeUp?.Changes.Any(change => change.Outside?.Contains(claimed, StringComparison.Ordinal) == true) == true)
        {
            return claimed;
        }

        return action.Tainted ? "Text from outside this app"
            : wakeUp?.MessageId is not { } message ? "The bot’s own check"
            : chat.Find(new BotScope(wakeUp.BotId), message)?.Channel == MessageChannel.WhatsApp ? "Your WhatsApp message"
            : "Your message in this app";
    }
}
