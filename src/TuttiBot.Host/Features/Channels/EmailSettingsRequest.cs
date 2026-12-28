namespace TuttiBot.Host.Features.Channels;

/// <param name="Password">Blank to keep the stored one.</param>
public sealed record EmailSettingsRequest(string? Server, int Port, string? User, string? Password, string? OwnerAddress, string? Notices = null);
