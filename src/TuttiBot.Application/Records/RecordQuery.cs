using System.Text.Json;
using TuttiBot.Application.Actions;

namespace TuttiBot.Application.Records;

/// <summary>One named question that bots can ask of the shared records, with the arguments it takes.</summary>
/// <param name="Use">The arguments and what it finds, as the thinking prompt says it.</param>
public sealed record RecordQuery(string Name, string Use, FieldRule[] Arguments, Func<JsonElement, Found<QueryRow>> Run);
