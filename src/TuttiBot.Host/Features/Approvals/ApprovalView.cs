using System.Text.Json;
using TuttiBot.Domain.Actions;

namespace TuttiBot.Host.Features.Approvals;

public sealed record ApprovalView(
    Guid Id, Guid BotId, string Bot, string Kind, string Reason, JsonElement Values, IReadOnlyList<ActionFile> Files,
    string Digest, ApprovalState State, DateTimeOffset ExpiresAt, bool Untrusted)
{
    public static ApprovalView Of(ApprovalRequest request, string bot) => new(
        request.Id, request.BotId, bot, request.Content.Kind, request.Reason,
        JsonSerializer.Deserialize<JsonElement>(request.Content.Values), request.Content.Files, request.Digest, request.State,
        request.ExpiresAt, request.Untrusted);
}
