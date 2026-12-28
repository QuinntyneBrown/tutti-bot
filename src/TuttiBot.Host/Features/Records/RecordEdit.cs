using System.Text.Json;

namespace TuttiBot.Host.Features.Records;

public sealed record RecordEdit(JsonElement Values, Guid[]? BotIds, DateTimeOffset? WrittenAt);
