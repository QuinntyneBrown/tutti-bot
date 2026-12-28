using System.Text.Json;
using TuttiBot.Application.Chat;
using TuttiBot.Application.Think;
using TuttiBot.Domain.Bots;
using TuttiBot.Domain.Wake;

namespace TuttiBot.Application.Records;

/// <summary>The contacts that the message or the changes name, and what is due in the next 14 days (L2-009).</summary>
public sealed class RecordsSection(RecordQueryCatalog catalog, IChatStore chats) : IPromptSection
{
    public const int Days = 14;

    public IEnumerable<PromptPart> Parts(Bot bot, WakeUp wakeUp)
    {
        var said = wakeUp.MessageId is { } id ? chats.Find(new(bot.Id), id)?.Text : null;
        var text = string.Join('\n', wakeUp.Changes.SelectMany(change => new[] { change.Text, change.Outside }).Prepend(said));
        return Rows("Contacts named here", "contacts.named", new { text })
            .Concat(Rows($"Due in the next {Days} days", "followups.due", new { days = Days }));
    }

    private IEnumerable<PromptPart> Rows(string heading, string query, object arguments) =>
        catalog.Run(query, JsonSerializer.SerializeToElement(arguments)).Rows
            .Select(row => new PromptPart(heading, row.Text, 2, row.Untrusted ? "shared record" : null));
}
