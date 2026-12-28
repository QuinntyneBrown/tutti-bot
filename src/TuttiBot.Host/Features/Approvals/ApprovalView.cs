using System.Text.Json;
using TuttiBot.Application.Actions;
using TuttiBot.Domain.Actions;

namespace TuttiBot.Host.Features.Approvals;

public sealed record ApprovalView(
    Guid Id, Guid BotId, string Bot, string Kind, string Title, string Reason, JsonElement Values, IReadOnlyList<ActionFile> Files,
    JsonElement? Current, string Digest, ApprovalState State, DateTimeOffset ExpiresAt, bool Untrusted)
{
    public static ApprovalView Of(ApprovalRequest request, string bot) => new(
        request.Id, request.BotId, bot, request.Content.Kind, ActionTitle.Of(request.Content.Kind, request.Content.Values), request.Reason,
        JsonSerializer.Deserialize<JsonElement>(request.Content.Values), request.Content.Files,
        request.Content.Current is { } current ? JsonSerializer.Deserialize<JsonElement>(current) : null, request.Digest, request.State,
        request.ExpiresAt, request.Untrusted);
}
