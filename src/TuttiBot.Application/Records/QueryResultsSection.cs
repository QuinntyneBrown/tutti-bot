using System.Text.Json;
using TuttiBot.Application.Actions;
using TuttiBot.Application.Think;
using TuttiBot.Domain.Actions;
using TuttiBot.Domain.Bots;
using TuttiBot.Domain.Wake;

namespace TuttiBot.Application.Records;

/// <summary>
/// The records that the queries of this wake-up find, as they are now. Nothing is kept of a result, so a record
/// that was deleted since is not in it.
/// </summary>
public sealed class QueryResultsSection(IActionStore actions, RecordQueryCatalog catalog) : IPromptSection
{
    /// <summary>What one result may take of the prompt.</summary>
    public const int Length = 8000;

    private const string Heading = "What you looked up";

    public IEnumerable<PromptPart> Parts(Bot bot, WakeUp wakeUp) =>
        actions.Done(wakeUp.Id, RecordsQueryKind.Name).SelectMany(Result);

    private IEnumerable<PromptPart> Result(BotAction action)
    {
        using var held = JsonDocument.Parse(action.Values);
        var (query, arguments) = (held.RootElement.GetProperty("query").GetString()!, held.RootElement.GetProperty("arguments"));
        var found = catalog.Run(query, arguments);
        var length = 0;
        var rows = found.Rows.TakeWhile(row => (length += row.Text.Length) <= Length).ToList();
        var left = found.Remaining + found.Rows.Count - rows.Count;
        return
        [
            // What was asked after reading outside text can itself hold outside text.
            new(Heading, $"{query} {arguments.GetRawText()}", 1, action.Tainted ? "your query" : null),
            new(Heading, $"{rows.Count} found{(left > 0 ? $" and {left} more that are not shown. Ask for less" : "")}.", 1),
            .. rows.Select(row => new PromptPart(Heading, row.Text, 1, row.Untrusted ? "shared record" : null)),
        ];
    }
}
