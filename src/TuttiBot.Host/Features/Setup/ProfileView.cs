using TuttiBot.Application.Status;

namespace TuttiBot.Host.Features.Setup;

public sealed record ProfileView(string Name, string Purpose, ProfileState State, string? CheckedCli = null, DateTimeOffset? CheckedOn = null);
