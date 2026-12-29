using System.Text.Json;

namespace TuttiBot.Application.Actions;

public sealed class AccountSignupKind : IActionKind
{
    public const string Name = "account.signup";
    public string Kind => Name;

    public string Use =>
        """{"site":"https://…","email":"…","purpose":"…"} requests creating an account. Always asks; nothing can currently carry it out.""";

    public string? Refuse(JsonElement values) => FieldRule.Refuse(
        values,
        FieldRule.Text("site", 500),
        FieldRule.Text("email", 254),
        FieldRule.Text("purpose", 2000));
}
