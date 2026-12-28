using System.Globalization;
using TuttiBot.Application.Bots;
using TuttiBot.Domain.Records;

namespace TuttiBot.Application.Records;

/// <summary>Writes a record as one line for a prompt, with who wrote it, when and from which source.</summary>
public sealed class RecordText(IBotStore bots, IRecordStore records)
{
    public Found<QueryRow> Rows<T>(Found<T> found) where T : SharedRecord
    {
        var writers = bots.List().ToDictionary(bot => bot.Id, bot => bot.Name);
        var contacts = records.ContactNames([.. found.Rows.OfType<LifeEvent>().SelectMany(happens => happens.ContactIds).Distinct()]);
        return new([.. found.Rows.Select(record => new QueryRow(Line(record, writers, contacts), record.Untrusted))], found.Remaining);
    }

    private static string Line(SharedRecord record, Dictionary<Guid, string> writers, IReadOnlyDictionary<Guid, string> contacts)
    {
        var what = record switch
        {
            Contact contact => Named(contact.Name, contact.Notes),
            Entity entity => Named(entity.Name, entity.Kind),
            LifeEvent happens => Day(happens.Date) + (happens.Yearly ? ", every year, " : " ") + Named(happens.Title, happens.Notes)
                + (happens.ContactIds.Count == 0 ? "" : $", with {string.Join(", ", happens.ContactIds.Select(id => $"{contacts[id]} [{id}]"))}"),
            _ => throw new InvalidOperationException($"No words for {record.GetType().Name}"),
        };
        var writer = record.WrittenBy is { } bot ? writers.GetValueOrDefault(bot, "a deleted bot") : "the owner";
        var due = record.FollowUp is { } followUp ? $" (follow up on {Day(followUp.On)})" : "";
        return $"- [{record.Id}] {what}{due}, written by {writer} on {Day(record.WrittenAt)}, source: {record.Source}";
    }

    private static string Named(string name, string notes) => notes.Length == 0 ? name : $"{name}: {notes}";

    private static string Day(IFormattable day) => day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
}
