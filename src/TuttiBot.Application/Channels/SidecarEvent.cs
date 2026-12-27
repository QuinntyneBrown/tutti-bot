namespace TuttiBot.Application.Channels;

/// <summary>One event of the sidecar protocol. <see cref="Type"/> says which of the other fields it carries.</summary>
public sealed record SidecarEvent(
    string Type,
    string? Id = null,
    string? From = null,
    string? Chat = null,
    bool FromMe = false,
    bool Group = false,
    string? Text = null,
    DateTimeOffset? At = null,
    string? State = null,
    string? Code = null,
    DateTimeOffset? ExpiresAt = null);
