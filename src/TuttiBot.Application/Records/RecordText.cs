using System.Globalization;
using TuttiBot.Application.Bots;
using TuttiBot.Domain.Records;

namespace TuttiBot.Application.Records;

/// <summary>Writes a record as one line for a prompt, with who wrote it, when and from which source.</summary>
public sealed class RecordText(IBotStore bots)
{
    public Found<QueryRow> Rows<T>(Found<T> found) where T : SharedRecord
    {
        var names = bots.List().ToDictionary(bot => bot.Id, bot => bot.Name);
        return new([.. found.Rows.Select(record => new QueryRow(Line(record, names), record.Untrusted))], found.Remaining);
    }

    private static string Line(SharedRecord record, Dictionary<Guid, string> names)
    {
        var what = record switch
        {
            Contact contact => Named(contact.Name, contact.Notes),
            _ => throw new InvalidOperationException($"No words for {record.GetType().Name}"),
        };
        var writer = record.WrittenBy is { } bot ? names.GetValueOrDefault(bot, "a deleted bot") : "the owner";
        var due = record.FollowUp is { } followUp ? $" (follow up on {Day(followUp.On)})" : "";
        return $"- [{record.Id}] {what}{due}, written by {writer} on {Day(record.WrittenAt)}, source: {record.Source}";
    }

    private static string Named(string name, string notes) => notes.Length == 0 ? name : $"{name}: {notes}";

    private static string Day(IFormattable day) => day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
}
