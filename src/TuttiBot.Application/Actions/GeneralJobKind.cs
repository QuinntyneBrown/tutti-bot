using System.Text.Json;

namespace TuttiBot.Application.Actions;

public sealed class GeneralJobKind : IActionKind
{
    public const string Name = "job.run";
    public const int TitleLength = 200;
    public const int PromptLength = 16_000;

    public string Kind => Name;

    public string Use =>
        """{"title":"…","prompt":"…"} asks the owner to approve an open-ended Tutti job with the exact prompt shown.""";

    public string? Refuse(JsonElement values) => FieldRule.Refuse(
        values,
        FieldRule.Text("title", TitleLength),
        FieldRule.Text("prompt", PromptLength));
}
