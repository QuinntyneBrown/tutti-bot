using System.Text.Json;

namespace TuttiBot.Application.Actions;

public sealed class MoneySpendKind : IActionKind
{
    public const string Name = "money.spend";
    public string Kind => Name;

    public string Use =>
        """{"amount":0,"currency":"USD","merchant":"…","description":"…"} requests spending money. Always asks; nothing can currently carry it out.""";

    public string? Refuse(JsonElement values) => FieldRule.Refuse(
        values,
        new FieldRule("amount", value => value.ValueKind == JsonValueKind.Number && value.TryGetDecimal(out var amount) && amount > 0),
        new FieldRule("currency", value => FieldRule.IsText(value, 10)),
        FieldRule.Text("merchant", 200),
        FieldRule.Text("description", 2000));
}
